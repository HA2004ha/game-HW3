using System.Collections.Generic;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Reads the LevelDataSO of the scene and runs its rounds: builds the
    /// formation from the wave table, sprinkles asteroids from round two on,
    /// hands the last round to the boss and reports clears back to the
    /// GameManager (which autosaves and, on the boss, switches the scene).
    /// </summary>
    public sealed class WaveRunner : MonoBehaviour
    {
        public LevelDataSO level;
        public Transform ship;

        [Tooltip("One chicken prefab per breed, index = ChickenKind.")]
        public List<GameObject> chickenPrefabs = new List<GameObject>();

        public GameObject eggPrefab;
        public GameObject asteroidPrefab;
        public GameObject giftPrefab;
        public GameObject foodPrefab;
        public GameObject bossPrefab;

        [Tooltip("Pooled particle bursts, looked up by the names BurstFx.Play uses.")]
        public GameObject featherPrefab;
        public GameObject explosionPrefab;
        public GameObject shatterPrefab;

        private readonly List<EnemyChicken> alive = new List<EnemyChicken>();
        private readonly List<Asteroid> asteroids = new List<Asteroid>();
        private BossController boss;
        private Formation formation;
        private float clearCheckAt;
        private bool roundRunning;

        public int AliveCount => alive.Count;
        public BossController Boss => boss;

        /// <summary>Pre-allocates every pool this stage will ever need so play never instantiates.</summary>
        public void WarmPools()
        {
            foreach (var prefab in chickenPrefabs)
            {
                if (prefab != null) ObjectPool.For(prefab).Warm(36);
            }

            if (eggPrefab != null) ObjectPool.For(eggPrefab).Warm(80);
            if (asteroidPrefab != null) ObjectPool.For(asteroidPrefab).Warm(4);
            if (giftPrefab != null) ObjectPool.For(giftPrefab).Warm(6);
            if (foodPrefab != null) ObjectPool.For(foodPrefab).Warm(12);
            if (bossPrefab != null) ObjectPool.For(bossPrefab).Warm(1);
            if (featherPrefab != null) ObjectPool.For(featherPrefab).Warm(24);
            if (explosionPrefab != null) ObjectPool.For(explosionPrefab).Warm(8);
            if (shatterPrefab != null) ObjectPool.For(shatterPrefab).Warm(12);
        }

        private void Awake()
        {
            BurstFx.Register("Feathers", featherPrefab);
            BurstFx.Register("Explosion", explosionPrefab);
            BurstFx.Register("Shatter", shatterPrefab);
        }

        private void OnEnable()
        {
            GameEvents.RoundChanged += OnRoundChanged;
        }

        private void OnDisable()
        {
            GameEvents.RoundChanged -= OnRoundChanged;
        }

        private void OnRoundChanged(int levelNumber, int round)
        {
            if (GameManager.Instance == null) return;
            if (levelNumber != GameManager.Instance.LevelIndex + 1) return;
            StartRound(round);
        }

        public void StartRound(int round)
        {
            ClearField();
            roundRunning = false;

            var wave = level != null && round >= 1 && round <= level.waves.Length
                ? level.waves[round - 1]
                : null;
            if (wave == null) return;

            if (wave.isBoss)
            {
                SpawnBoss(wave);
            }
            else
            {
                SpawnFlock(wave);
            }

            SpawnAsteroids(wave);
            roundRunning = true;
            clearCheckAt = Time.time + 1.5f;
        }

        private void SpawnFlock(WaveDataSO wave)
        {
            var columns = Mathf.Clamp(Mathf.CeilToInt(wave.count / 3f), 5, 9);
            formation = new Formation(wave.count, new Vector2(0f, 3.4f - Mathf.Max(0, columns - 6) * 0.2f),
                level.speedScale)
            {
                SweepSpeed = 0.5f * level.speedScale,
                SweepAmplitude = 2.2f + wave.roundNumber * 0.1f
            };

            for (var i = 0; i < wave.count; i++)
            {
                var prefab = chickenPrefabs[(int)wave.kind];
                var go = ObjectPool.For(prefab).Get(EntryPosition(i, wave), Quaternion.identity);
                var chicken = go.GetComponent<EnemyChicken>();
                chicken.SourcePrefab = prefab;
                chicken.giftPrefab = giftPrefab;
                chicken.foodPrefab = foodPrefab;
                chicken.Deploy(wave.kind, wave.health, wave.speed * level.speedScale,
                    wave.eggInterval / level.speedScale, wave.diveChance, wave.giftChance, wave.foodChance,
                    wave.fire == FirePattern.DiveBomb, i, formation, ship, eggPrefab);
                alive.Add(chicken);
            }
        }

        private Vector3 EntryPosition(int slot, WaveDataSO wave)
        {
            var path = level.entryWaypoints;
            var t = path != null && path.Length > 0
                ? path[Mathf.Min(slot / 3, path.Length - 1)]
                : new Vector2(0f, 6f);

            switch (wave.entry)
            {
                case EntryPattern.Sweep:
                    return new Vector3(-10.5f + (slot % 9) * 0.4f, t.y + 1.2f - slot / 9 * 0.4f, 0f);
                case EntryPattern.Zigzag:
                    return new Vector3(t.x + (slot % 2 == 0 ? -1.5f : 1.5f), t.y + slot * 0.45f, 0f);
                case EntryPattern.SideSlide:
                    return new Vector3(slot % 2 == 0 ? -11f : 11f, t.y - slot * 0.2f, 0f);
                default:
                    return new Vector3(t.x + (slot % 9 - 4) * 0.5f, 8f + slot / 9 * 1.1f, 0f);
            }
        }

        private void SpawnBoss(WaveDataSO wave)
        {
            var go = ObjectPool.For(bossPrefab).Get(new Vector3(0f, 6.5f, 0f), Quaternion.identity);
            boss = go.GetComponent<BossController>();
            boss.SourcePrefab = bossPrefab;
            boss.Begin(wave, ship, eggPrefab, chickenPrefabs[(int)ChickenKind.Helper], foodPrefab);
            GameEvents.RaiseBossShown(true);
        }

        private void SpawnAsteroids(WaveDataSO wave)
        {
            for (var i = 0; i < wave.asteroidCount; i++)
            {
                var go = ObjectPool.For(asteroidPrefab).Get(
                    new Vector3(Random.Range(-8f, 8f), Random.Range(4f, 7f), 0f), Quaternion.identity);
                var asteroid = go.GetComponent<Asteroid>();
                asteroid.SourcePrefab = asteroidPrefab;
                asteroid.foodPrefab = foodPrefab;
                asteroid.Begin(wave.asteroidHealth, 0.8f + i * 0.25f);
                asteroids.Add(asteroid);
            }
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;
            if (!roundRunning || Time.time < clearCheckAt) return;

            alive.RemoveAll(c => c == null || !c.gameObject.activeInHierarchy);
            asteroids.RemoveAll(a => a == null || !a.gameObject.activeInHierarchy);

            // Boss rounds end through BossController -> GameManager.BossDefeated.
            if (boss != null) return;

            if (alive.Count == 0)
            {
                clearCheckAt = float.MaxValue;
                gm.RoundCleared();
            }
        }

        private void ClearField()
        {
            roundRunning = false;
            foreach (var chicken in alive)
            {
                if (chicken != null) chicken.Release();
            }

            alive.Clear();

            foreach (var asteroid in asteroids)
            {
                if (asteroid != null) asteroid.Release();
            }

            asteroids.Clear();

            if (boss != null)
            {
                boss.Release();
                boss = null;
                GameEvents.RaiseBossShown(false);
            }

            foreach (var egg in Object.FindObjectsByType<EggProjectile>())
            {
                if (egg != null) egg.Release();
            }

            foreach (var pickup in Object.FindObjectsByType<Pickup>())
            {
                if (pickup != null) pickup.Release();
            }
        }

        private void OnDestroy()
        {
            ClearField();
        }
    }
}
