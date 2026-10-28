namespace ChickenStorm
{
    public enum GamePhase
    {
        Menu,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    public enum ChickenKind
    {
        Layer,
        Jetpack,
        Gem,
        Mecha,
        Space,
        Tank,
        Helper
    }

    public enum EntryPattern
    {
        GridDrop,
        Sweep,
        Zigzag,
        SideSlide
    }

    public enum FirePattern
    {
        Lay,
        Hover,
        DiveBomb
    }

    public enum WeaponPattern
    {
        Single,
        Dual,
        Spread
    }

    public static class GameRules
    {
        public const int StartLives = 3;
        public const int StartMissiles = 2;
        public const int MaxPowerLevel = 3;
        public const int MaxMissiles = 9;
        public const float InvincibleSeconds = 1.6f;
        public const float FoodPerDrop = 0.34f;
        public const int AsteroidMissileDamage = 15;
        public const int BossMissilePercent = 20;
        public const int RoundClearBonus = 250;

        public static int KillScore(ChickenKind kind)
        {
            switch (kind)
            {
                case ChickenKind.Layer: return 100;
                case ChickenKind.Jetpack: return 150;
                case ChickenKind.Gem: return 200;
                case ChickenKind.Mecha: return 300;
                case ChickenKind.Space: return 250;
                case ChickenKind.Tank: return 400;
                default: return 50;
            }
        }
    }
}
