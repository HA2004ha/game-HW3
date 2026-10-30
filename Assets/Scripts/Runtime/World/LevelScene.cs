using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Scene-level glue for a stage: makes sure the persistent GameManager
    /// exists, drops the ship at its start spot and kicks the first round
    /// after a scene load (fresh, continued or retried).
    /// </summary>
    public sealed class LevelScene : MonoBehaviour
    {
        public LevelDataSO level;
        public WaveRunner runner;
        public ShipController ship;
        public ShipHealth health;
        public ParallaxStarfield starfield;

        // Start, not OnEnable: every UI panel must have subscribed to the
        // events before this scene raises its first transition.
        private void Start()
        {
            var gm = GameManager.Ensure();
            if (gm.Phase != GamePhase.Playing) return;

            if (ship != null) ship.SnapToStart();
            health?.ResetState();

            if (starfield != null && level != null) starfield.Configure(level);
            AudioDirector.Instance?.PlayStageMusic(level);

            if (level != null)
            {
                GameEvents.RaiseTransition(string.Format("STAGE {0}  -  {1}", level.levelNumber, level.stageTitle));
            }

            runner.WarmPools();
            var round = gm.ConsumePendingRound();
            runner.StartRound(round);
        }
    }
}
