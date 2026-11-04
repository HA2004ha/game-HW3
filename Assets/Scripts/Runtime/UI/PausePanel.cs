using UnityEngine;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>
    /// Esc overlay. Only Resume and Main Menu: no restart and no manual save,
    /// so a player cannot skip the price of a lost round from here.
    /// </summary>
    public sealed class PausePanel : MonoBehaviour
    {
        public Button resumeButton;
        public Button menuButton;

        private void Start()
        {
            resumeButton.onClick.AddListener(() => GameManager.Instance?.Resume());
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
