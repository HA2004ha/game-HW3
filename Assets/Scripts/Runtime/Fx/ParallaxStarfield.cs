using System.Collections;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Two scrolling quad layers of generated star tiles. The stage's speed
    /// scale multiplies each layer, so every stage reads as a different
    /// depth of space.
    /// </summary>
    public sealed class ParallaxStarfield : MonoBehaviour
    {
        [System.Serializable]
        public class Layer
        {
            public Renderer renderer;
            public float scrollSpeed = 0.4f;
            public Color tint = Color.white;
        }

        public Layer[] layers;

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            foreach (var layer in layers)
            {
                if (layer.renderer == null) continue;
                var mat = layer.renderer.sharedMaterial;
                if (mat == null || mat.mainTexture == null) continue;

                var offset = mat.mainTextureOffset;
                offset.y -= layer.scrollSpeed * Time.deltaTime;
                offset.y %= 1f;
                mat.mainTextureOffset = offset;
            }
        }

        public void Configure(LevelDataSO level)
        {
            var scale = level != null ? level.speedScale : 1f;
            foreach (var layer in layers)
            {
                if (layer.renderer == null) continue;
                var mat = layer.renderer.sharedMaterial;
                if (mat != null) mat.color = layer.tint;
                layer.scrollSpeed *= scale;
            }
        }
    }


    /// <summary>
    /// Pool registry for one-shot fx: feathers, explosions and the blast
    /// shockwave ring. Names match the prefab labels the editor builder uses.
    /// </summary>
    public static class BurstFx
    {
        private static readonly System.Collections.Generic.Dictionary<string, GameObject> registry =
            new System.Collections.Generic.Dictionary<string, GameObject>();

        public static void Register(string name, GameObject prefab)
        {
            registry[name] = prefab;
        }

        public static void Play(string name, Vector3 position)
        {
            if (!registry.TryGetValue(name, out var prefab) || prefab == null) return;
            var go = ObjectPool.For(prefab).Get(position, Quaternion.identity);
            var auto = go.GetComponent<AutoRelease>();
            if (auto != null) auto.Begin();
        }
    }


}
