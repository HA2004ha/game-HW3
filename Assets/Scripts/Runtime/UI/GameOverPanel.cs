using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>Defeat screen: retry resumes the stage at its round 1.</summary>
    public sealed class GameOverPanel : MonoBehaviour
    {
        public Button retryButton;
        public Button menuButton;
        public Text scoreText;

        private void Start()
        {
            retryButton.onClick.AddListener(() => GameManager.Instance?.Retry());
            menuButton.onClick.AddListener(() => GameManager.Instance?.QuitToMenu());
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            GameEvents.PhaseChanged += OnPhase;
        }

        private void OnDestroy()
        {
            GameEvents.PhaseChanged -= OnPhase;
        }

        private void OnPhase(GamePhase phase)
        {
            var on = phase == GamePhase.GameOver;
            gameObject.SetActive(on);
            if (on && scoreText != null)
            {
                scoreText.text = "FINAL SCORE " + (GameManager.Instance != null
                    ? GameManager.Instance.Score.ToString("D6") : "000000");
            }
        }
    }
}
