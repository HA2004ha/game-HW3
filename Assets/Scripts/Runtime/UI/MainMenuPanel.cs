using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>
    /// Title screen. Continue is only interactable when a save exists,
    /// exactly as the homework asks, and the settings fold holds the two
    /// volume sliders.
    /// </summary>
    public sealed class MainMenuPanel : MonoBehaviour
    {
        public Button newGameButton;
        public Button continueButton;
        public Button settingsButton;
        public Button quitButton;
        public GameObject settingsRoot;
        public Slider musicSlider;
        public Slider sfxSlider;
        public AudioClip menuMusic;

        private void Start()
        {
            var gm = GameManager.Ensure();
            gm.PhaseFromMenu();

            newGameButton.onClick.AddListener(() => gm.NewGame());
            continueButton.onClick.AddListener(() => gm.ContinueGame());
            settingsButton.onClick.AddListener(() => settingsRoot.SetActive(!settingsRoot.activeSelf));
            quitButton.onClick.AddListener(() => Application.Quit());

            musicSlider.onValueChanged.AddListener(v => AudioDirector.Instance?.SetVolumes(
                v, sfxSlider.value));
            sfxSlider.onValueChanged.AddListener(v => AudioDirector.Instance?.SetVolumes(
                musicSlider.value, v));

            settingsRoot.SetActive(false);
            Refresh();
            AudioDirector.Instance?.PlayMenuMusic(menuMusic);
        }

        private void OnEnable()
        {
            GameEvents.PhaseChanged += OnPhase;
        }

        private void OnDisable()
        {
            GameEvents.PhaseChanged -= OnPhase;
        }

        private void OnPhase(GamePhase phase)
        {
            if (phase == GamePhase.Menu) Refresh();
        }

        private void Refresh()
        {
            continueButton.interactable = SaveSystem.Exists();
            continueButton.image.color = continueButton.interactable
                ? new Color(0.85f, 0.9f, 1f, 1f)
                : new Color(0.4f, 0.42f, 0.48f, 1f);

            var saved = SaveSystem.Read();
            var title = GetComponentInChildren<Text>();
            if (saved != null && title != null && title.name == "SaveHint")
            {
                title.text = string.Format("last save: stage {0} round {1}  score {2}",
                    saved.levelIndex + 1, saved.round, saved.score);
            }

            musicSlider.SetValueWithoutNotify(AudioDirector.Instance != null
                ? AudioDirector.Instance.musicVolume : 0.5f);
            sfxSlider.SetValueWithoutNotify(AudioDirector.Instance != null
                ? AudioDirector.Instance.sfxVolume : 0.8f);
        }
    }




}
