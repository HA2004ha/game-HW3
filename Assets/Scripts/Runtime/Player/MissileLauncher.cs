using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// The secondary super missile: right mouse or X. It is a screen-clearing
    /// bomb, not a travelling projectile — eggs and helpers vanish, tough
    /// enemies eat 15 points of damage and a boss loses 20 percent of its
    /// maximum health.
    /// </summary>
    public sealed class MissileLauncher : MonoBehaviour
    {
        public GameObject blastFxPrefab;

        private ShipControls controls;

        private void Awake()
        {
            controls = GetComponentInParent<ShipControls>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing || controls == null) return;

            if (controls.SecondaryPressedThisFrame() && gm.Missiles > 0)
            {
                Detonate(transform.position);
            }
        }

        public void Detonate(Vector2 origin)
        {
            GameManager.Instance?.ConsumeMissile();
            ScreenBomb.Execute(origin);

            if (blastFxPrefab != null)
            {
                var fx = ObjectPool.For(blastFxPrefab).Get(origin, Quaternion.identity);
                var shock = fx.GetComponent<Shockwave>();
                if (shock != null) shock.SourcePrefab = blastFxPrefab;
            }

            GameEvents.RaiseSound("missile");
            GameEvents.RaiseSound("explosion");
            ScreenShake.Shake(0.6f, 0.45f);
        }
    }

    public static class ScreenBomb
    {
        public static int EggsCleared { get; private set; }
        public static int ChickensCleared { get; private set; }

        public static void Execute(Vector2 origin)
        {
            EggsCleared = 0;
            ChickensCleared = 0;

            foreach (var egg in Object.FindObjectsByType<EggProjectile>())
            {
                if (egg == null) continue;
                egg.Release();
                EggsCleared++;
            }

            foreach (var chicken in Object.FindObjectsByType<EnemyChicken>())
            {
                if (chicken == null) continue;
                if (chicken.Kind == ChickenKind.Helper)
                {
                    chicken.Kill(false);
                    ChickensCleared++;
                }
                else
                {
                    chicken.Hit(GameRules.AsteroidMissileDamage);
                }
            }

            foreach (var asteroid in Object.FindObjectsByType<Asteroid>())
            {
                if (asteroid != null) asteroid.Hit(GameRules.AsteroidMissileDamage);
            }

            foreach (var boss in Object.FindObjectsByType<BossController>())
            {
                if (boss != null) boss.HitPercent(GameRules.BossMissilePercent);
            }
        }
    }
}
