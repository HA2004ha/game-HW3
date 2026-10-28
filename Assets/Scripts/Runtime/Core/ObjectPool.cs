using System.Collections.Generic;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// GameObject pool keyed by prefab. Nothing is instantiated during play:
    /// pools are warmed on scene load and objects only toggle their active
    /// state, with particle systems explicitly stopped on release
    /// (the homework's StopAction = Disable rule).
    /// </summary>
    public sealed class ObjectPool
    {
        private static readonly Dictionary<GameObject, ObjectPool> pools = new Dictionary<GameObject, ObjectPool>();

        private readonly GameObject prefab;
        private Transform root;
        private readonly Stack<GameObject> free = new Stack<GameObject>();

        /// <summary>
        /// The instances currently sitting in <see cref="free"/>. A spawner that
        /// still holds a reference to an already retired object can release it a
        /// second time, and without this guard the stack would hand the same
        /// GameObject out for two slots.
        /// </summary>
        private readonly HashSet<GameObject> retired = new HashSet<GameObject>();

        public static ObjectPool For(GameObject prefab)
        {
            if (prefab == null) return null;
            if (!pools.TryGetValue(prefab, out var pool))
            {
                pool = new ObjectPool(prefab);
                pools[prefab] = pool;
            }

            return pool;
        }

        public static void ClearRegistry()
        {
            pools.Clear();
        }

        private ObjectPool(GameObject prefab)
        {
            this.prefab = prefab;
        }

        /// <summary>
        /// The holder lives outside every scene, so a pool keeps its instances
        /// across a stage load instead of re-instantiating them.
        /// </summary>
        private Transform Root
        {
            get
            {
                if (root != null) return root;

                var holder = GameObject.Find("ObjectPools");
                if (holder == null)
                {
                    holder = new GameObject("ObjectPools");

                    // Only a live player may keep the holder across scene loads;
                    // EditMode tests build pools too, and DontDestroyOnLoad is
                    // play-mode only there.
                    if (Application.isPlaying) Object.DontDestroyOnLoad(holder);
                }

                root = new GameObject(prefab.name).transform;
                root.SetParent(holder.transform, false);
                return root;
            }
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject instance;
            if (free.Count > 0)
            {
                instance = free.Pop();
                retired.Remove(instance);
            }
            else
            {
                instance = Object.Instantiate(prefab, Root);
                instance.name = prefab.name;
            }

            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);

            foreach (var particle in instance.GetComponentsInChildren<ParticleSystem>(true))
            {
                particle.Clear();
                particle.Play();
            }

            return instance;
        }

        public void Release(GameObject instance)
        {
            if (instance == null || !retired.Add(instance)) return;

            foreach (var particle in instance.GetComponentsInChildren<ParticleSystem>(true))
            {
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            instance.SetActive(false);
            instance.transform.SetParent(Root, false);
            free.Push(instance);
        }

        public void Warm(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var go = Object.Instantiate(prefab, Root);
                go.SetActive(false);
                free.Push(go);
                retired.Add(go);
            }
        }

        public int IdleCount => free.Count;
    }
}
