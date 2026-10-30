using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Stage boss. The homework wants a finite state machine, so the fight is
    /// three explicit state objects (barrage -> assault -> enraged) selected
    /// through a State pattern enum, with health-threshold transitions.
    /// </summary>
    public sealed class BossController : PooledBehaviour
    {
        public int MaxHealth { get; private set; }
        public int Health { get; private set; }
        public bool Alive { get; private set; }
        public BossPhase Phase { get; private set; }

        private BossState[] states;
        private Transform ship;
        private GameObject eggPrefab;
        private GameObject helperPrefab;
        private GameObject foodPrefab;
        private float anchorX;
        private float nextEggAt;
        private float nextHelperAt;
        private SpriteRenderer visual;
        private float flashUntil;

        public float HealthRatio => MaxHealth > 0 ? (float)Health / MaxHealth : 0f;

        private void Awake()
        {
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        public void Begin(WaveDataSO wave, Transform ship, GameObject eggPrefab, GameObject helperPrefab,
            GameObject foodPrefab)
        {
            this.ship = ship;
            this.eggPrefab = eggPrefab;
            this.helperPrefab = helperPrefab;
            this.foodPrefab = foodPrefab;

            MaxHealth = wave.bossHealth;
            Health = MaxHealth;
            Alive = true;
            Phase = BossPhase.Barrage;

            states = new BossState[]
            {
                new BarrageState(),
                new AssaultState(),
                new EnragedState()
            };
            states[(int)Phase].Enter(this);

            nextEggAt = Time.time + 1.2f;
            nextHelperAt = Time.time + 5f;
            anchorX = 0f;
            GameEvents.RaiseBossHealth(1f);
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !Alive || gm.Phase != GamePhase.Playing) return;

            // Stately hover near the top, sweeping a little wider each phase.
            var t = Time.time * (0.35f + (int)Phase * 0.12f);
            transform.position = new Vector3(Mathf.Sin(t) * (3.5f + (int)Phase), 3.9f + Mathf.Sin(t * 1.3f) * 0.4f, 0f);

            states[(int)Phase].Tick(this);

            if (visual != null)
            {
                var lit = Time.time < flashUntil ? 2.4f : 1f;
                visual.color = new Color(lit, lit, lit);
            }
        }

        public void Hit(int damage)
        {
            if (!Alive) return;
            Health = Mathf.Max(0, Health - damage);
            flashUntil = Time.time + 0.07f;
            GameEvents.RaiseBossHealth(HealthRatio);
            CheckPhase();
            if (Health <= 0) Die();
        }

        public void HitPercent(int percent)
        {
            Hit(Mathf.Max(1, MaxHealth * percent / 100));
        }

        private void CheckPhase()
        {
            var next = HealthRatio <= 0.3f ? BossPhase.Enraged
                : HealthRatio <= 0.65f ? BossPhase.Assault
                : BossPhase.Barrage;

            if (next == Phase) return;

            states[(int)Phase].Exit(this);
            Phase = next;
            states[(int)Phase].Enter(this);
            GameEvents.RaiseSound("boss_phase");
            ScreenShake.Shake(0.5f, 0.4f);
        }

        private void Die()
        {
            Alive = false;
            GameEvents.RaiseBossShown(false);
            GameEvents.RaiseSound("boss_die");
            BurstFx.Play("Explosion", transform.position);
            BurstFx.Play("Feathers", transform.position);
            ScreenShake.Shake(0.9f, 0.8f);
            GameManager.Instance?.AddScore(2000);

            if (foodPrefab != null)
            {
                for (var i = 0; i < 3; i++)
                {
                    var go = ObjectPool.For(foodPrefab).Get(
                        (Vector2)transform.position + new Vector2(i - 1, -1f), Quaternion.identity);
                    var pickup = go.GetComponent<Pickup>();
                    pickup.SourcePrefab = foodPrefab;
                    var drift = go.GetComponent<FallingDrift>();
                    if (drift != null) drift.Begin();
                }
            }

            Release();
            GameManager.Instance?.BossDefeated();
        }

        // ---------------------------------------------------------------- attacks

        public void LayEgg(Vector2 pos, Vector2 vel)
        {
            var go = ObjectPool.For(eggPrefab).Get(pos, Quaternion.identity);
            var egg = go.GetComponent<EggProjectile>();
            egg.SourcePrefab = eggPrefab;
            egg.Drop(vel);
        }

        public void FireAimedFan(int shots, float spreadDegrees, float speed)
        {
            if (ship == null) return;
            var dir = ((Vector2)ship.position - (Vector2)transform.position).normalized;
            var baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            for (var i = 0; i < shots; i++)
            {
                var angle = baseAngle + (i - (shots - 1) * 0.5f) * spreadDegrees;
                var d = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                LayEgg((Vector2)transform.position + Vector2.down * 0.8f, d * speed);
            }
        }

        public void FireRing(int shots, float speed)
        {
            for (var i = 0; i < shots; i++)
            {
                var angle = (float)i / shots * Mathf.PI * 2f;
                LayEgg((Vector2)transform.position, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed);
            }
        }

        public void SummonHelper()
        {
            var go = ObjectPool.For(helperPrefab).Get(
                (Vector2)transform.position + new Vector2(Random.Range(-1.5f, 1.5f), -0.8f),
                Quaternion.identity);
            var chicken = go.GetComponent<EnemyChicken>();
            chicken.SourcePrefab = helperPrefab;
            chicken.Deploy(ChickenKind.Helper, 1, 2.6f, 99f, 0.35f, 0f, 0.15f, true,
                -1, IdleFormation, ship, null);
            chicken.StartDive();
        }

        private static readonly Formation IdleFormation = new Formation(1, Vector2.zero, 1f);

        public float NextEggAt { get => nextEggAt; set => nextEggAt = value; }
        public float NextHelperAt { get => nextHelperAt; set => nextHelperAt = value; }
    }

    public enum BossPhase
    {
        Barrage = 0,
        Assault = 1,
        Enraged = 2
    }

    /// <summary>State pattern base for the boss FSM.</summary>
    public abstract class BossState
    {
        public abstract void Enter(BossController boss);
        public abstract void Tick(BossController boss);
        public virtual void Exit(BossController boss) { }
    }

    /// <summary>Phase 1: rhythmic aimed egg volleys.</summary>
    public sealed class BarrageState : BossState
    {
        public override void Enter(BossController boss)
        {
            boss.NextEggAt = Time.time + 1.5f;
        }

        public override void Tick(BossController boss)
        {
            if (Time.time < boss.NextEggAt) return;
            boss.NextEggAt = Time.time + 2.2f;
            boss.FireAimedFan(5, 9f, 3.4f);
            GameEvents.RaiseSound("boss_barrage");
        }
    }

    /// <summary>Phase 2: faster fire plus summoned helper chickens.</summary>
    public sealed class AssaultState : BossState
    {
        public override void Enter(BossController boss)
        {
            boss.NextEggAt = Time.time + 0.8f;
            boss.NextHelperAt = Time.time + 4f;
        }

        public override void Tick(BossController boss)
        {
            if (Time.time >= boss.NextEggAt)
            {
                boss.NextEggAt = Time.time + 1.1f;
                boss.FireAimedFan(3, 14f, 4.2f);
            }

            if (Time.time >= boss.NextHelperAt)
            {
                boss.NextHelperAt = Time.time + 6f;
                boss.SummonHelper();
                boss.SummonHelper();
                GameEvents.RaiseSound("summon");
            }
        }
    }

    /// <summary>Phase 3 enraged: ring barrages, constant helpers, no rest.</summary>
    public sealed class EnragedState : BossState
    {
        public override void Enter(BossController boss)
        {
            boss.NextEggAt = Time.time + 0.5f;
            boss.NextHelperAt = Time.time + 2.5f;
        }

        public override void Tick(BossController boss)
        {
            if (Time.time >= boss.NextEggAt)
            {
                boss.NextEggAt = Time.time + 1.6f;
                boss.FireRing(10, 3.2f);
                boss.FireAimedFan(3, 10f, 4.6f);
                GameEvents.RaiseSound("boss_barrage");
            }

            if (Time.time >= boss.NextHelperAt)
            {
                boss.NextHelperAt = Time.time + 4f;
                boss.SummonHelper();
            }
        }
    }
}
