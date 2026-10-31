using System.Collections;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Camera trauma shake: exponential decay noise applied on top of the
    /// base position so gameplay positions stay untouched.
    /// </summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        public static ScreenShake Main;

        private Camera cam;
        private Vector3 basePosition;
        private float trauma;

        public static void Shake(float amount, float duration)
        {
            if (Main == null) return;
            Main.trauma = Mathf.Clamp01(Main.trauma + amount);
            Main.startPositioning();
        }

        private void Awake()
        {
            Main = this;
            cam = Camera.main;
            basePosition = cam != null ? cam.transform.localPosition : Vector3.zero;
        }

        private void startPositioning() { }

        private void LateUpdate()
        {
            if (cam == null) return;

            if (trauma > 0f)
            {
                trauma = Mathf.Max(0f, trauma - Time.unscaledDeltaTime * 1.6f);
                var x = Mathf.PerlinNoise(Time.time * 60f, 0f) - 0.5f;
                var y = Mathf.PerlinNoise(0f, Time.time * 60f) - 0.5f;
                cam.transform.localPosition = basePosition +
                    new Vector3(x, y, 0f) * (trauma * trauma * 0.6f);
            }
            else
            {
                cam.transform.localPosition = basePosition;
            }
        }
    }
}
