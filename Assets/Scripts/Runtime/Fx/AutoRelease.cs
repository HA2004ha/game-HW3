using System.Collections;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>Retires a one-shot fx object after its lifetime.</summary>
    public sealed class AutoRelease : PooledBehaviour
    {
        public float lifetime = 0.8f;
        private float releaseAt;

        public void Begin()
        {
            releaseAt = Time.time + lifetime;
        }

        private void OnEnable()
        {
            Begin();
        }

        private void Update()
        {
            if (Time.time >= releaseAt) Release();
        }
    }
}
