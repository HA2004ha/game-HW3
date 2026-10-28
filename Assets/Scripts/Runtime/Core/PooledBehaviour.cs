using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Base for every pooled gameplay object. The spawner assigns SourcePrefab
    /// (the asset the pool was built from) so an object can retire itself.
    /// Spawn/release state resets happen in OnEnable/OnDisable of each subclass.
    /// </summary>
    public abstract class PooledBehaviour : MonoBehaviour
    {
        public GameObject SourcePrefab;

        public void Release()
        {
            var pool = SourcePrefab != null ? ObjectPool.For(SourcePrefab) : null;
            if (pool != null) pool.Release(gameObject);
            else Destroy(gameObject);
        }
    }
}
