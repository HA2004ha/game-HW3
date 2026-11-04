using UnityEngine;

namespace ChickenStorm
{
    public enum ChickenState
    {
        Entering,
        Formation,
        Diving
    }

    /// <summary>
    /// One chicken of any breed. The breed only changes stats and art;
    /// behaviour is the shared enter -> formation -> lay/dive loop.
    /// </summary>
    public sealed class EnemyChicken : PooledBehaviour
    {
        public ChickenKind Kind { get; private set; }
        public ChickenState State { get; private set; }

        public int Health { get; private set; }
        public int MaxHealth { get; private set; }

        private float speed = 1f;
        private float eggInterval = 3.5f;
        private float diveChance = 0.02f;
        private float giftChance = 0.08f;
        private float foodChance = 0.25f;
        private bool diveOnly;

        private int slotIndex;
        private Formation formation;
        private float nextEggAt;
        private Vector2 diveVelocity;
        private Transform ship;
        private SpriteRenderer visual;
        private Color baseColor = Color.white;
        private float flashUntil;

        private void Awake()
        {
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        public void Deploy(ChickenKind kind, int health, float speed, float eggInterval, float diveChance,
            float giftChance, float foodChance, bool diveOnly, int slot, Formation formation, Transform ship,
            GameObject eggPrefabRef)
        {
            this.eggPrefab = eggPrefabRef;
            Kind = kind;
            Health = MaxHealth = Mathf.Max(1, health);
            this.speed = speed;
            this.eggInterval = eggInterval;
            this.diveChance = diveChance;
            this.giftChance = giftChance;
            this.foodChance = foodChance;
            this.diveOnly = diveOnly;
            slotIndex = slot;
            this.formation = formation;
            this.ship = ship;
            State = ChickenState.Entering;
            nextEggAt = Time.time + Random.Range(1.5f, eggInterval);
        }

        private GameObject eggPrefab;

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            switch (State)
            {
                case ChickenState.Entering:
                    TickEntering();
                    break;
                case ChickenState.Formation:
                    TickFormation();
                    break;
                default:
                    TickDiving();
                    break;
            }

            if (visual != null && flashUntil > 0f)
            {
                var lit = Time.time < flashUntil ? 2.6f : 1f;
                visual.color = new Color(lit, lit, lit);
            }
        }

        private void TickEntering()
        {
            var target = formation.SlotWorld(slotIndex);
            var pos = Vector2.MoveTowards(transform.position, target, speed * 4.2f * Time.deltaTime);
            transform.position = pos;
            if (Vector2.Distance(pos, target) < 0.12f) State = ChickenState.Formation;
        }

        private void TickFormation()
        {
            transform.position = Vector2.Lerp(transform.position, formation.SlotWorld(slotIndex),
                Mathf.Clamp01(speed * 6f * Time.deltaTime));

            if (!diveOnly && Time.time >= nextEggAt)
            {
                nextEggAt = Time.time + eggInterval * Random.Range(0.7f, 1.4f);
                LayEgg();
            }

            if (diveChance > 0f && Random.value < diveChance * Time.deltaTime * 10f) StartDive();
        }

        private void TickDiving()
        {
            transform.position += (Vector3)(diveVelocity * Time.deltaTime);
            if (transform.position.y < -7.2f)
            {
                // Passed the ship: loop in from the top and rejoin the formation.
                var pos = transform.position;
                pos.y = 7.4f;
                transform.position = pos;
                State = ChickenState.Entering;
            }
        }

        public void StartDive()
        {
            if (ship == null) return;
            State = ChickenState.Diving;
            diveVelocity = ((Vector2)ship.position - (Vector2)transform.position).normalized * speed * 5.5f;
            GameEvents.RaiseSound("dive");
        }

        public void LayEgg()
        {
            if (eggPrefab == null) return;
            var go = ObjectPool.For(eggPrefab).Get((Vector2)transform.position + Vector2.up * -0.5f,
                Quaternion.identity);
            var egg = go.GetComponent<EggProjectile>();
            egg.SourcePrefab = eggPrefab;
            egg.Drop(new Vector2(Random.Range(-0.6f, 0.6f), -4.5f - speed));
            GameEvents.RaiseSound("egg_lay");
        }

        public void Hit(int damage)
        {
            Health -= damage;
            flashUntil = Time.time + 0.09f;
            if (Health <= 0) Kill(true);
        }

        public void Kill(bool scored)
        {
            if (scored)
            {
                GameManager.Instance?.AddScore(GameRules.KillScore(Kind));
                MaybeDropLoot();
                GameEvents.RaiseSound("chicken_die");
                BurstFx.Play("Feathers", transform.position);
            }

            formation?.NotifyDead(slotIndex);
            State = ChickenState.Entering;
            Release();
        }

        private void MaybeDropLoot()
        {
            var pos = (Vector2)transform.position;

            if (giftPrefab != null && Kind == ChickenKind.Gem)
            {
                DropLoot(giftPrefab, pos, true);
            }
            else if (giftPrefab != null && Random.value < giftChance)
            {
                DropLoot(giftPrefab, pos, true);
            }

            if (foodPrefab != null && Random.value < foodChance)
            {
                DropLoot(foodPrefab, pos + Vector2.down * 0.3f, false);
            }
        }

        private void DropLoot(GameObject prefab, Vector2 pos, bool weaponGift)
        {
            var go = ObjectPool.For(prefab).Get(pos, Quaternion.identity);
            var pickup = go.GetComponent<Pickup>();
            pickup.SourcePrefab = prefab;
            pickup.isWeaponGift = weaponGift;
            var drift = go.GetComponent<FallingDrift>();
            if (drift != null) drift.Begin();
        }

        public GameObject giftPrefab;
        public GameObject foodPrefab;
    }

    /// <summary>
    /// The living grid a wave of chickens hangs on: an anchor that sweeps
    /// horizontally plus a per-slot offset, so the whole formation breathes
    /// like the classic arcade flock.
    /// </summary>
    public sealed class Formation
    {
        public Vector2 Anchor;
        public int Columns = 8;
        public float SpacingX = 1.35f;
        public float SpacingY = 1.15f;
        public float SweepAmplitude = 2.2f;
        public float SweepSpeed = 0.6f;
        public float BobAmplitude = 0.18f;

        private readonly int count;
        private readonly System.Random rng;

        public Formation(int count, Vector2 anchor, float seedScale)
        {
            this.count = count;
            Anchor = anchor;
            rng = new System.Random((int)(seedScale * 100000f) + count);
        }

        public Vector2 SlotWorld(int slot)
        {
            var col = slot % Columns;
            var row = slot / Columns;
            var t = Time.timeSinceLevelLoad * SweepSpeed;

            var x = Anchor.x + (col - (Columns - 1) * 0.5f) * SpacingX
                + Mathf.Sin(t) * SweepAmplitude;
            var y = Anchor.y - row * SpacingY
                + Mathf.Sin(t * 1.7f + slot * 0.35f) * BobAmplitude;
            return new Vector2(x, y);
        }

        public void NotifyDead(int slot) { }
    }
}
