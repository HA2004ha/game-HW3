using System;

namespace ChickenStorm
{
    /// <summary>
    /// Central C#-event hub. Systems talk through these actions instead of hard
    /// references so the UI, audio and fx layers stay decoupled from gameplay.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GamePhase> PhaseChanged;
        public static event Action<int> ScoreChanged;
        public static event Action<int> LivesChanged;
        public static event Action<int> MissilesChanged;
        public static event Action<int> PowerLevelChanged;
        public static event Action<float> FoodProgressChanged;
        public static event Action<int, int> RoundChanged;
        public static event Action<string> TransitionMessage;
        public static event Action<float> BossHealthChanged;
        public static event Action<bool> BossShown;
        public static event Action ShipDamaged;
        public static event Action<string> SoundRequested;

        public static void RaisePhase(GamePhase p) => PhaseChanged?.Invoke(p);
        public static void RaiseScore(int s) => ScoreChanged?.Invoke(s);
        public static void RaiseLives(int l) => LivesChanged?.Invoke(l);
        public static void RaiseMissiles(int m) => MissilesChanged?.Invoke(m);
        public static void RaisePower(int p) => PowerLevelChanged?.Invoke(p);
        public static void RaiseFood(float f) => FoodProgressChanged?.Invoke(f);
        public static void RaiseRound(int level, int round) => RoundChanged?.Invoke(level, round);
        public static void RaiseTransition(string text) => TransitionMessage?.Invoke(text);
        public static void RaiseBossHealth(float ratio) => BossHealthChanged?.Invoke(ratio);
        public static void RaiseBossShown(bool on) => BossShown?.Invoke(on);
        public static void RaiseShipDamaged() => ShipDamaged?.Invoke();
        public static void RaiseSound(string name) => SoundRequested?.Invoke(name);

        /// <summary>PlayMode tests unsubscribe between scenes to avoid leaks.</summary>
        public static void ResetAll()
        {
            PhaseChanged = null;
            ScoreChanged = null;
            LivesChanged = null;
            MissilesChanged = null;
            PowerLevelChanged = null;
            FoodProgressChanged = null;
            RoundChanged = null;
            TransitionMessage = null;
            BossHealthChanged = null;
            BossShown = null;
            ShipDamaged = null;
            SoundRequested = null;
        }
    }
}
