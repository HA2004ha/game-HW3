using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChickenStorm
{
    /// <summary>
    /// The one persistent game state. Lives on a DontDestroyOnLoad bootstrap
    /// object and survives every scene switch, carrying score, lives, weapon
    /// power and the current level/round across scene loads.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Tooltip("One LevelDataSO per playable stage, in order.")]
        public List<LevelDataSO> levels = new List<LevelDataSO>();

        public GamePhase Phase { get; private set; } = GamePhase.Menu;
        public int Score { get; private set; }
        public int Lives { get; private set; } = GameRules.StartLives;
        public int Missiles { get; private set; } = GameRules.StartMissiles;
        public int PowerLevel { get; private set; } = 1;
        public float FoodProgress { get; private set; }
        public int LevelIndex { get; private set; }
        public int Round { get; private set; } = 1;

        /// <summary>Round the freshly loaded scene must start at; 0 = nothing pending.</summary>
        public int PendingRound { get; private set; }

        public static GameManager Ensure()
        {
            if (Instance != null) return Instance;

            var existing = FindAnyObjectByType<GameManager>();
            if (existing != null)
            {
                Instance = existing;
                DontDestroyOnLoad(existing.gameObject);
                return existing;
            }

            var go = new GameObject("GameManager");
            Instance = go.AddComponent<GameManager>();
            DontDestroyOnLoad(go);
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void PhaseFromMenu()
        {
            Time.timeScale = 1f;
            SetPhase(GamePhase.Menu);
        }

        public LevelDataSO CurrentLevel =>
            levels != null && LevelIndex >= 0 && LevelIndex < levels.Count ? levels[LevelIndex] : null;

        public string SceneNameFor(int levelIndex) =>
            levelIndex >= 0 && levelIndex < levels.Count ? levels[levelIndex].sceneName : null;

        // ---------------------------------------------------------------- flow

        public void NewGame()
        {
            Score = 0;
            Lives = GameRules.StartLives;
            Missiles = GameRules.StartMissiles;
            PowerLevel = 1;
            FoodProgress = 0f;
            LevelIndex = 0;
            Round = 1;
            PendingRound = 1;

            GameEvents.RaiseScore(Score);
            GameEvents.RaiseLives(Lives);
            GameEvents.RaiseMissiles(Missiles);
            GameEvents.RaisePower(PowerLevel);
            GameEvents.RaiseFood(FoodProgress);

            SaveSystem.Write(Snapshot());
            SetPhase(GamePhase.Playing);
            Load(CurrentLevel);
        }

        public void ContinueGame()
        {
            var data = SaveSystem.Read();
            if (data == null) return;

            LevelIndex = Mathf.Clamp(data.levelIndex, 0, Mathf.Max(0, levels.Count - 1));
            Round = Mathf.Max(1, data.round);
            Score = data.score;
            Missiles = data.missiles;
            PowerLevel = Mathf.Clamp(data.powerLevel, 1, GameRules.MaxPowerLevel);
            Lives = Mathf.Clamp(data.lives, 1, GameRules.StartLives);
            FoodProgress = Mathf.Clamp01(data.food);
            PendingRound = Round;

            GameEvents.RaiseScore(Score);
            GameEvents.RaiseLives(Lives);
            GameEvents.RaiseMissiles(Missiles);
            GameEvents.RaisePower(PowerLevel);
            GameEvents.RaiseFood(FoodProgress);

            SetPhase(GamePhase.Playing);
            Load(CurrentLevel);
        }

        /// <summary>Called by the wave runner once a round is fully cleared.</summary>
        public void RoundCleared()
        {
            Score += GameRules.RoundClearBonus;
            GameEvents.RaiseScore(Score);

            if (Round >= (CurrentLevel != null ? CurrentLevel.rounds : Round))
            {
                BossDefeated();
                return;
            }

            Round++;
            PendingRound = Round;
            SaveSystem.Write(Snapshot());
            GameEvents.RaiseRound(LevelIndex + 1, Round);
            GameEvents.RaiseTransition(string.Format("STAGE {0}  -  ROUND {1}", LevelIndex + 1, Round));
        }

        /// <summary>The stage boss just died: advance the scene or end the run.</summary>
        public void BossDefeated()
        {
            if (LevelIndex + 1 < levels.Count)
            {
                LevelIndex++;
                Round = 1;
                PendingRound = 1;
                SaveSystem.Write(Snapshot());
                GameEvents.RaiseRound(LevelIndex + 1, Round);
                GameEvents.RaiseTransition(string.Format("STAGE {0}  -  {1}", LevelIndex + 1, CurrentLevel.stageTitle));
                SetPhase(GamePhase.Playing);
                Load(CurrentLevel);
            }
            else
            {
                Victory();
            }
        }

        public void GameOver()
        {
            // The save is rewound to the fresh start of the level: round 1,
            // three lives, basic weapon. Retry then just reloads that scene.
            Round = 1;
            PendingRound = 1;
            SaveSystem.Write(new SaveData(LevelIndex, 1, Score, GameRules.StartLives,
                GameRules.StartMissiles, 1, 0f));
            SetPhase(GamePhase.GameOver);
        }

        public void Retry()
        {
            Lives = GameRules.StartLives;
            PowerLevel = 1;
            Missiles = GameRules.StartMissiles;
            FoodProgress = 0f;
            Round = 1;
            PendingRound = 1;

            GameEvents.RaiseLives(Lives);
            GameEvents.RaisePower(PowerLevel);
            GameEvents.RaiseMissiles(Missiles);
            GameEvents.RaiseFood(FoodProgress);

            SetPhase(GamePhase.Playing);
            Load(CurrentLevel);
        }

        public void Victory()
        {
            SaveSystem.Delete();
            SetPhase(GamePhase.Victory);
        }

        public void QuitToMenu()
        {
            // No manual save: the pause menu must not let a player park an
            // unfinished round. Continue picks up the last auto-saved round.
            SetPhase(GamePhase.Menu);
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        public void TogglePause()
        {
            if (Phase == GamePhase.Playing)
            {
                SetPhase(GamePhase.Paused);
                Time.timeScale = 0f;
            }
            else if (Phase == GamePhase.Paused)
            {
                Resume();
            }
        }

        public void Resume()
        {
            if (Phase != GamePhase.Paused) return;
            Time.timeScale = 1f;
            SetPhase(GamePhase.Playing);
        }

        // ---------------------------------------------------------------- state

        public void AddScore(int amount)
        {
            Score += amount;
            GameEvents.RaiseScore(Score);
        }

        public void LoseLife()
        {
            Lives = Mathf.Max(0, Lives - 1);
            GameEvents.RaiseLives(Lives);
            GameEvents.RaiseShipDamaged();

            // A hit costs one weapon step, but never the basic single shot.
            DemotePower();

            if (Lives <= 0) GameOver();
        }

        public void UpgradePower()
        {
            if (PowerLevel >= GameRules.MaxPowerLevel) return;
            PowerLevel++;
            GameEvents.RaisePower(PowerLevel);
        }

        public void DemotePower()
        {
            if (PowerLevel <= 1) return;
            PowerLevel--;
            GameEvents.RaisePower(PowerLevel);
        }

        public bool ConsumeMissile()
        {
            if (Missiles <= 0) return false;
            Missiles--;
            GameEvents.RaiseMissiles(Missiles);
            return true;
        }

        public void AddFood(float amount)
        {
            FoodProgress += amount;
            if (FoodProgress >= 1f)
            {
                FoodProgress = 0f;
                Missiles = Mathf.Min(GameRules.MaxMissiles, Missiles + 1);
                GameEvents.RaiseMissiles(Missiles);
                GameEvents.RaiseSound("pickup_missile");
            }

            GameEvents.RaiseFood(FoodProgress);
        }

        public SaveData Snapshot() =>
            new SaveData(LevelIndex, Round, Score, Lives, Missiles, PowerLevel, FoodProgress);

        /// <summary>LevelScene calls this once the new scene is awake and ready.</summary>
        public int ConsumePendingRound()
        {
            var round = PendingRound == 0 ? Round : PendingRound;
            Round = round;
            PendingRound = 0;
            GameEvents.RaiseRound(LevelIndex + 1, round);
            return round;
        }

        private void Load(LevelDataSO level)
        {
            if (level == null) return;
            Time.timeScale = 1f;
            SceneManager.LoadScene(level.sceneName);
        }

        private void SetPhase(GamePhase phase)
        {
            Phase = phase;
            GameEvents.RaisePhase(phase);
        }
    }
}
