using UnityEngine;

namespace ChickenStorm
{
    /// <summary>Enemy egg: falls, can be popped mid-air, damages the ship.</summary>
    public sealed class EggProjectile : PooledBehaviour
    {
        private Vector2 velocity;

        public void Drop(Vector2 vel)
        {
            velocity = vel;
        }

        /// <summary>Pops the shell into specks and retires the egg.</summary>
        public void Break()
        {
            BurstFx.Play("Shatter", transform.position);
            Release();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            transform.position += (Vector3)(velocity * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, 0f, Time.time * 90f);
            if (transform.position.y < -7f) Release();
        }
    }


}
