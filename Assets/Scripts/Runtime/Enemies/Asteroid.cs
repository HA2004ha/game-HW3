using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Slow tumbling hazard that shares the sky with the flock from round 2
    /// on. Bullets chip it away; a super missile does a flat 15.
    /// </summary>
    public sealed class Asteroid : PooledBehaviour
    {
        public int Health { get; private set; }
        public GameObject foodPrefab;

        private float fallSpeed = 1.1f;
        private float spin = 40f;
        private SpriteRenderer visual;
        private float flashUntil;

        private void Awake()
        {
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        public void Begin(int health, float fallSpeed)
        {
            Health = health;
            this.fallSpeed = fallSpeed;
            spin = Random.Range(-55f, 55f);
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            transform.position += Vector3.up * (-fallSpeed * Time.deltaTime);
            transform.Rotate(0f, 0f, spin * Time.deltaTime);

            if (visual != null)
            {
                var lit = Time.time < flashUntil ? 2.2f : 1f;
                visual.color = new Color(lit, lit, lit);
            }

            if (transform.position.y < -7.5f)
            {
                transform.position = new Vector3(Random.Range(-9f, 9f), 7.5f, 0f);
            }
        }

        public void Hit(int damage)
        {
            Health -= damage;
            flashUntil = Time.time + 0.08f;
            if (Health <= 0) Die();
        }

        private void Die()
        {
            GameManager.Instance?.AddScore(250);
            GameEvents.RaiseSound("asteroid_die");
            BurstFx.Play("Explosion", transform.position);
            ScreenShake.Shake(0.2f, 0.2f);

            if (foodPrefab != null)
            {
                var go = ObjectPool.For(foodPrefab).Get(transform.position, Quaternion.identity);
                var pickup = go.GetComponent<Pickup>();
                pickup.SourcePrefab = foodPrefab;
                pickup.isWeaponGift = false;
                var drift = go.GetComponent<FallingDrift>();
                if (drift != null) drift.Begin();
            }

            Release();
        }
    }
}
