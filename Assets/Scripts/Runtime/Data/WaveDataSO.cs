using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// One round of chickens: which breed, how many, how they enter, how
    /// they attack and what hazards share the sky with them.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveData", menuName = "ChickenStorm/Wave Data")]
    public sealed class WaveDataSO : ScriptableObject
    {
        public int roundNumber = 1;
        public ChickenKind kind = ChickenKind.Layer;
        public int count = 12;
        public int health = 1;
        public float speed = 1f;

        public EntryPattern entry = EntryPattern.GridDrop;
        public FirePattern fire = FirePattern.Lay;

        [Tooltip("Average seconds between egg drops per chicken.")]
        public float eggInterval = 3.5f;

        [Tooltip("Chance per second that a formation chicken peels off into a dive.")]
        public float diveChance = 0.02f;

        [Tooltip("Chance that a killed chicken leaves a weapon gift box.")]
        public float giftChance = 0.08f;

        [Tooltip("Chance that a killed chicken leaves food.")]
        public float foodChance = 0.25f;

        public int asteroidCount = 0;
        public int asteroidHealth = 4;

        public bool isBoss = false;
        public int bossHealth = 60;
        public string displayName = "Round";
    }
}
