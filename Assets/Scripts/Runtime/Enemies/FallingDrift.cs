using UnityEngine;

namespace ChickenStorm
{
    /// <summary>Shared falling motion for gift boxes and food drops.</summary>
    public sealed class FallingDrift : MonoBehaviour
    {
        public float fallSpeed = 2.6f;
        public float sway = 0.9f;

        private float bornAt;
        private float baseX;

        public void Begin()
        {
            bornAt = Time.time;
            baseX = transform.position.x;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            transform.position += Vector3.up * (-fallSpeed * Time.deltaTime);
            transform.position += Vector3.right * (Mathf.Sin((Time.time - bornAt) * 2.4f) * sway * Time.deltaTime);

            if (transform.position.y < -6.6f)
            {
                var pooled = GetComponent<PooledBehaviour>();
                if (pooled != null) pooled.Release();
                else Destroy(gameObject);
            }
        }
    }
}
