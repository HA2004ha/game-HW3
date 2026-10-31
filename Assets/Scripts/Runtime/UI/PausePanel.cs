using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>
    /// Esc overlay. Restart replays the stage from its saved round; leaving
    /// to the menu writes the save first so Continue picks up exactly here.
    /// </summary>
    public sealed class PausePanel : MonoBehaviour
    {
        public Button resumeButton;
        public Button restartButton;
        public Button menuButton;

        private void Start()
        {
            resumeButton.onClick.AddListener(() => GameManager.Instance?.Resume());
            restartButton.onClick.AddListener(() => GameManager.Instance?.Retry());
            menuButton.onClick.AddListener(() => GameManager.Instance?.QuitToMenu());
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            // The panel hides itself, so the hook cannot live in OnEnable:
            // the first SetActive(false) would unsubscribe it for good.
            GameEvents.PhaseChanged += OnPhase;
        }

        private void OnDestroy()
        {
            GameEvents.PhaseChanged -= OnPhase;
        }

        private void OnPhase(GamePhase phase)
        {
            gameObject.SetActive(phase == GamePhase.Paused);
        }
    }
}
