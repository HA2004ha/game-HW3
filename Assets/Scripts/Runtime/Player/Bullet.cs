using System.Collections.Generic;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Player projectile. Pooled; also pops eggs in mid-air, which the
    /// homework explicitly asks for.
    /// </summary>
    public sealed class Bullet : PooledBehaviour
    {
        public int Damage { get; private set; } = 1;

        private Vector2 velocity;

        public void Launch(Vector2 vel, int damage)
        {
            velocity = vel;
            Damage = damage;
        }

        private void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);

            var y = transform.position.y;
            var x = transform.position.x;
            if (y > 7.5f || y < -7f || x < -12f || x > 12f) Release();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("EnemyBody"))
            {
                var chicken = other.GetComponentInParent<EnemyChicken>();
                if (chicken != null)
                {
                    chicken.Hit(Damage);
                    Release();
                }
            }
            else if (other.CompareTag("EnemyShot"))
            {
                var egg = other.GetComponentInParent<EggProjectile>();
                if (egg != null)
                {
                    egg.Release();
                    GameManager.Instance?.AddScore(10);
                    GameEvents.RaiseSound("egg_pop");
                    Release();
                }
            }
            else if (other.CompareTag("Asteroid"))
            {
                var asteroid = other.GetComponentInParent<Asteroid>();
                if (asteroid != null)
                {
                    asteroid.Hit(Damage);
                    Release();
                }
            }
            else if (other.CompareTag("Boss"))
            {
                other.GetComponentInParent<BossController>()?.Hit(Damage);
                Release();
            }
        }
    }
}
