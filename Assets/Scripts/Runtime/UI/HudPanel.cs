using UnityEngine;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>
    /// In-game status strip: stage/round, score, lives, missiles, the food
    /// progress meter and the boss health bar that only appears for a boss.
    /// </summary>
    public sealed class HudPanel : MonoBehaviour
    {
        public Text scoreText;
        public Text roundText;
        public Text missilesText;
        public Image[] lifeIcons;
        public Image foodBar;
        public GameObject bossBarRoot;
        public Image bossBar;

        private void OnEnable()
        {
            GameEvents.ScoreChanged += OnScore;
            GameEvents.LivesChanged += OnLives;
            GameEvents.MissilesChanged += OnMissiles;
            GameEvents.FoodProgressChanged += OnFood;
            GameEvents.RoundChanged += OnRound;
            GameEvents.BossHealthChanged += OnBossHealth;
            GameEvents.BossShown += OnBossShown;

            var gm = GameManager.Instance;
            if (gm != null)
            {
                OnScore(gm.Score);
                OnLives(gm.Lives);
                OnMissiles(gm.Missiles);
                OnFood(gm.FoodProgress);
                OnRound(gm.LevelIndex + 1, gm.Round);
            }
        }

        private void OnDisable()
        {
            GameEvents.ScoreChanged -= OnScore;
            GameEvents.LivesChanged -= OnLives;
            GameEvents.MissilesChanged -= OnMissiles;
            GameEvents.FoodProgressChanged -= OnFood;
            GameEvents.RoundChanged -= OnRound;
            GameEvents.BossHealthChanged -= OnBossHealth;
            GameEvents.BossShown -= OnBossShown;
        }

        private void OnScore(int score)
        {
            if (scoreText != null) scoreText.text = "SCORE " + score.ToString("D6");
        }

        private void OnLives(int lives)
        {
            if (lifeIcons == null) return;
            for (var i = 0; i < lifeIcons.Length; i++)
            {
                lifeIcons[i].enabled = i < lives;
            }
        }

        private void OnMissiles(int missiles)
        {
            if (missilesText != null) missilesText.text = "MISSILES x" + missiles;
        }

        private void OnFood(float progress)
        {
            if (foodBar != null) foodBar.fillAmount = Mathf.Clamp01(progress);
        }

        private void OnRound(int level, int round)
        {
            if (roundText != null) roundText.text = "LEVEL " + level + "  ROUND " + round;
        }

        private void OnBossHealth(float ratio)
        {
            if (bossBar != null) bossBar.fillAmount = Mathf.Clamp01(ratio);
        }

        private void OnBossShown(bool shown)
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(shown);
            if (!shown && bossBar != null) bossBar.fillAmount = 1f;
        }
    }

}
