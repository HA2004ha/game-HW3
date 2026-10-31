using System.Collections;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>Expanding ring sprite used for the missile blast.</summary>
    public sealed class Shockwave : PooledBehaviour
    {
        public float maxScale = 14f;
        public float duration = 0.45f;

        private float bornAt;

        private void OnEnable()
        {
            bornAt = Time.time;
        }

        private void Update()
        {
            var t = (Time.time - bornAt) / duration;
            if (t >= 1f)
            {
                Release();
                return;
            }

            var s = Mathf.Lerp(0.5f, maxScale, t);
            transform.localScale = new Vector3(s, s, 1f);

            var sprite = GetComponentInChildren<SpriteRenderer>();
            if (sprite != null)
            {
                var c = sprite.color;
                c.a = 1f - t;
                sprite.color = c;
            }
        }
    }
}
