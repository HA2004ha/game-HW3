using UnityEngine;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>Big centered "STAGE n - ROUND m" flash between rounds.</summary>
    public sealed class RoundTransition : MonoBehaviour
    {
        public CanvasGroup group;
        public Text label;
        public float holdSeconds = 1.4f;

        private float hideAt;

        private void OnEnable()
        {
            GameEvents.TransitionMessage += Show;
            GameEvents.PhaseChanged += OnPhase;
            if (group != null) group.alpha = 0f;
        }

        private void OnDisable()
        {
            GameEvents.TransitionMessage -= Show;
            GameEvents.PhaseChanged -= OnPhase;
        }

        /// <summary>The banner must not sit on top of the pause, defeat or victory panels.</summary>
        private void OnPhase(GamePhase phase)
        {
            if (phase != GamePhase.Playing && group != null) group.alpha = 0f;
        }

        private void Show(string text)
        {
            if (label == null || group == null) return;
            label.text = text;
            group.alpha = 1f;
            hideAt = Time.unscaledTime + holdSeconds;
        }

        private void Update()
        {
            if (group != null && group.alpha > 0f && Time.unscaledTime >= hideAt)
            {
                group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.unscaledDeltaTime * 2f);
            }
        }
    }
}
