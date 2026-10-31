using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>
    /// Victory after the stage-3 boss: the save is already wiped by the
    /// GameManager, so the next New Game starts clean.
    /// </summary>
    public sealed class VictoryPanel : MonoBehaviour
    {
        public Button menuButton;
        public Text scoreText;

        private void Start()
        {
            menuButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("MainMenu");
            });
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
            var on = phase == GamePhase.Victory;
            gameObject.SetActive(on);
            if (on && scoreText != null)
            {
                scoreText.text = "RUN COMPLETE  " + (GameManager.Instance != null
                    ? GameManager.Instance.Score.ToString("D6") : "000000");
            }
        }
    }
}
