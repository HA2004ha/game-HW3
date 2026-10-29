using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Three lives, an invincibility window after every hit and the
    /// rage-fuelled rule from the homework: each hit bumps the power level
    /// one step (never past max, never back down).
    /// </summary>
    public sealed class ShipHealth : MonoBehaviour
    {
        private float invincibleUntil;
        private SpriteRenderer visual;

        public bool Invincible => Time.time < invincibleUntil;

        private void Awake()
        {
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (visual == null) return;

            if (Invincible)
            {
                var blink = Mathf.PingPong(Time.time * 12f, 1f);
                visual.color = new Color(1f, 1f, 1f, 0.35f + 0.65f * blink);
            }
            else if (visual.color.a < 0.99f)
            {
                visual.color = Color.white;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("EnemyShot"))
            {
                var egg = other.GetComponentInParent<EggProjectile>();
                if (egg != null) egg.Release();
                TakeDamage();
            }
            else if (other.CompareTag("EnemyBody"))
            {
                var chicken = other.GetComponentInParent<EnemyChicken>();
                if (chicken != null && chicken.State != ChickenState.Formation) chicken.Kill(false);
                TakeDamage();
            }
            else if (other.CompareTag("Asteroid"))
            {
                TakeDamage();
            }
            else if (other.CompareTag("Pickup"))
            {
                other.GetComponentInParent<Pickup>()?.Collect();
            }
        }

        public void TakeDamage()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing || Invincible) return;

            invincibleUntil = Time.time + GameRules.InvincibleSeconds;
            gm.LoseLife();

            // Damage drives the weapon up a step, per the spec.
            gm.UpgradePower();

            GameEvents.RaiseSound("ship_hit");
            ScreenShake.Shake(0.35f, 0.3f);
            BurstFx.Play("Feathers", transform.position);
        }

        public void ResetState()
        {
            invincibleUntil = 0f;
            if (visual != null) visual.color = Color.white;
        }
    }

}
