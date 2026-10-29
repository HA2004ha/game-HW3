using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Four-way ship movement, clamped to the play field, with a banking tilt
    /// for feel. Bounds are derived from the main camera viewport so the ship
    /// can never leave the screen.
    /// </summary>
    public sealed class ShipController : MonoBehaviour
    {
        public float speed = 7.5f;
        public float minX = -9.6f;
        public float maxX = 9.6f;
        public float minY = -5.1f;
        public float maxY = -1.4f;

        public ShipControls Controls { get; private set; }
        public Vector2 LastMove { get; private set; }

        private SpriteRenderer visual;

        private void Awake()
        {
            Controls = GetComponent<ShipControls>();
            visual = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            var phase = GameManager.Instance != null ? GameManager.Instance.Phase : GamePhase.Menu;
            if (phase != GamePhase.Playing || Controls == null) return;

            var move = Controls.ReadMove();
            LastMove = move;

            var pos = (Vector2)transform.position + move * (speed * Time.deltaTime);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            transform.position = pos;

            if (visual != null)
            {
                var tilt = -move.x * 10f;
                visual.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(
                    visual.transform.localEulerAngles.z, tilt, Time.deltaTime * 10f));
            }
        }

        public void SnapToStart()
        {
            transform.position = new Vector3(0f, minY + 0.4f, 0f);
            LastMove = Vector2.zero;
        }
    }
}
