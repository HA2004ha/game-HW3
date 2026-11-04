using UnityEditor;
using UnityEngine;

namespace ChickenStorm.EditorTools
{
    /// <summary>
    /// The whole content table of the game as ScriptableObject assets:
    /// three stages, their rounds, and the three primary weapon tiers.
    /// </summary>
    public static class ChickenData
    {
        public const string DataRoot = "Assets/Data";

        public static LevelDataSO Level(int index) =>
            AssetDatabase.LoadAssetAtPath<LevelDataSO>($"{DataRoot}/Levels/Level{index}.asset");

        public static WeaponDataSO Weapon(int index) =>
            AssetDatabase.LoadAssetAtPath<WeaponDataSO>($"{DataRoot}/Weapons/Weapon{index}.asset");

        public static void BuildAll()
        {
            PixelArt.EnsureFolder(DataRoot);
            PixelArt.EnsureFolder(DataRoot + "/Levels");
            PixelArt.EnsureFolder(DataRoot + "/Waves");
            PixelArt.EnsureFolder(DataRoot + "/Weapons");

            BuildWeapons();

            var waves1 = BuildLevel1Waves();
            var waves2 = BuildLevel2Waves();
            var waves3 = BuildLevel3Waves();

            BuildLevel(1, "Farm Fields", "Level1", "farm", 5, 1.0f,
                new Vector2(0f, 5.5f), waves1);
            BuildLevel(2, "Asteroid Belt", "Level2", "belt", 7, 1.25f,
                new Vector2(-4f, 5.5f), waves2);
            BuildLevel(3, "Deep Void", "Level3", "void", 10, 1.5f,
                new Vector2(4f, 5.5f), waves3);

            // Direct C# field writes do not dirty a loaded asset, so mark every
            // generated ScriptableObject before the save or the arrays stay empty.
            foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { DataRoot }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
                    AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null) EditorUtility.SetDirty(asset);
            }

            AssetDatabase.SaveAssets();
        }

        private static WeaponDataSO[] BuildWeapons()
        {
            var single = Create<WeaponDataSO>(DataRoot + "/Weapons", "Weapon1");
            single.weaponName = "Pea Blaster";
            single.pattern = WeaponPattern.Single;
            single.shots = 1;
            single.fireInterval = 0.30f;
            single.damage = 1;
            single.projectileSpeed = 13f;

            var dual = Create<WeaponDataSO>(DataRoot + "/Weapons", "Weapon2");
            dual.weaponName = "Twin Pea Blaster";
            dual.pattern = WeaponPattern.Dual;
            dual.shots = 2;
            dual.fireInterval = 0.26f;
            dual.damage = 1;
            dual.projectileSpeed = 14f;

            var spread = Create<WeaponDataSO>(DataRoot + "/Weapons", "Weapon3");
            spread.weaponName = "Scatter Cluck";
            spread.pattern = WeaponPattern.Spread;
            spread.shots = 3;
            spread.spreadDegrees = 22f;
            spread.fireInterval = 0.22f;
            spread.damage = 1;
            spread.projectileSpeed = 15f;

            return new[] { single, dual, spread };
        }

        private static WaveDataSO Wave(string folder, string name, int round, ChickenKind kind,
            int count, int health, float speed, EntryPattern entry, float eggInterval, float dive,
            int asteroids, bool boss = false, int bossHealth = 60, FirePattern fire = FirePattern.Lay)
        {
            var w = Create<WaveDataSO>(folder, name);
            w.roundNumber = round;
            w.kind = kind;
            w.count = count;
            w.health = health;
            w.speed = speed;
            w.entry = entry;
            w.fire = fire;
            w.eggInterval = eggInterval;
            w.diveChance = dive;
            w.giftChance = kind == ChickenKind.Gem ? 0.6f : 0.06f;
            w.foodChance = 0.28f;
            w.asteroidCount = asteroids;
            w.asteroidHealth = 4;
            w.isBoss = boss;
            w.bossHealth = bossHealth;
            w.displayName = boss ? "BOSS" : "Round " + round;
            return w;
        }

        private static WaveDataSO[] BuildLevel1Waves()
        {
            var folder = DataRoot + "/Waves/Level1";
            PixelArt.EnsureFolder(folder);
            return new[]
            {
                Wave(folder, "R1", 1, ChickenKind.Layer, 12, 1, 1.0f, EntryPattern.GridDrop, 4.2f, 0.01f, 0),
                Wave(folder, "R2", 2, ChickenKind.Layer, 15, 1, 1.1f, EntryPattern.Sweep, 4.0f, 0.02f, 1),
                Wave(folder, "R3", 3, ChickenKind.Layer, 18, 1, 1.2f, EntryPattern.Zigzag, 3.6f, 0.03f, 1),
                Wave(folder, "R4", 4, ChickenKind.Layer, 20, 2, 1.3f, EntryPattern.SideSlide, 3.2f, 0.05f, 2,
                    fire: FirePattern.DiveBomb),
                Wave(folder, "R5", 5, ChickenKind.Layer, 1, 1, 1f, EntryPattern.GridDrop, 2f, 0f, 0,
                    boss: true, bossHealth: 60)
            };
        }

        private static WaveDataSO[] BuildLevel2Waves()
        {
            var folder = DataRoot + "/Waves/Level2";
            PixelArt.EnsureFolder(folder);
            return new[]
            {
                Wave(folder, "R1", 1, ChickenKind.Jetpack, 14, 1, 1.3f, EntryPattern.Sweep, 3.8f, 0.05f, 0),
                Wave(folder, "R2", 2, ChickenKind.Jetpack, 16, 1, 1.4f, EntryPattern.GridDrop, 3.6f, 0.05f, 1),
                Wave(folder, "R3", 3, ChickenKind.Jetpack, 18, 2, 1.5f, EntryPattern.Zigzag, 3.4f, 0.07f, 1),
                Wave(folder, "R4", 4, ChickenKind.Gem, 16, 1, 1.3f, EntryPattern.SideSlide, 3.2f, 0.04f, 1),
                Wave(folder, "R5", 5, ChickenKind.Gem, 20, 2, 1.4f, EntryPattern.GridDrop, 3.0f, 0.05f, 2),
                Wave(folder, "R6", 6, ChickenKind.Mecha, 16, 3, 1.2f, EntryPattern.Sweep, 2.8f, 0.06f, 2,
                    fire: FirePattern.DiveBomb),
                Wave(folder, "R7", 7, ChickenKind.Mecha, 1, 1, 1f, EntryPattern.GridDrop, 2f, 0f, 0,
                    boss: true, bossHealth: 95)
            };
        }

        private static WaveDataSO[] BuildLevel3Waves()
        {
            var folder = DataRoot + "/Waves/Level3";
            PixelArt.EnsureFolder(folder);
            return new[]
            {
                Wave(folder, "R1", 1, ChickenKind.Space, 16, 2, 1.5f, EntryPattern.GridDrop, 3.2f, 0.05f, 0),
                Wave(folder, "R2", 2, ChickenKind.Space, 18, 2, 1.6f, EntryPattern.Sweep, 3.0f, 0.06f, 1),
                Wave(folder, "R3", 3, ChickenKind.Jetpack, 20, 2, 1.7f, EntryPattern.Zigzag, 2.8f, 0.08f, 1),
                Wave(folder, "R4", 4, ChickenKind.Gem, 20, 2, 1.6f, EntryPattern.SideSlide, 2.8f, 0.06f, 2),
                Wave(folder, "R5", 5, ChickenKind.Mecha, 18, 3, 1.4f, EntryPattern.GridDrop, 2.6f, 0.05f, 2),
                Wave(folder, "R6", 6, ChickenKind.Space, 22, 2, 1.7f, EntryPattern.Sweep, 2.5f, 0.07f, 2),
                Wave(folder, "R7", 7, ChickenKind.Mecha, 20, 3, 1.5f, EntryPattern.Zigzag, 2.4f, 0.06f, 2),
                Wave(folder, "R8", 8, ChickenKind.Space, 24, 3, 1.8f, EntryPattern.SideSlide, 2.3f, 0.09f, 2,
                    fire: FirePattern.DiveBomb),
                Wave(folder, "R9", 9, ChickenKind.Tank, 14, 4, 1.2f, EntryPattern.GridDrop, 2.2f, 0.05f, 2),
                Wave(folder, "R10", 10, ChickenKind.Space, 1, 1, 1f, EntryPattern.GridDrop, 2f, 0f, 0,
                    boss: true, bossHealth: 150)
            };
        }

        private static void BuildLevel(int number, string title, string scene, string environment,
            int rounds, float speedScale, Vector2 entry, WaveDataSO[] waves)
        {
            var level = Create<LevelDataSO>(DataRoot + "/Levels", "Level" + number);
            level.levelNumber = number;
            level.stageTitle = title;
            level.sceneName = scene;
            level.environmentName = environment;
            level.rounds = rounds;
            level.speedScale = speedScale;
            level.music = ChickenAudio.Load("Music", "stage" + number);
            level.entryWaypoints = new[]
            {
                entry,
                entry + new Vector2(4f, -1.5f),
                entry + new Vector2(-4f, -1.5f),
                entry + new Vector2(0f, -3f)
            };
            level.waves = waves;
        }

        private static T Create<T>(string folder, string name) where T : ScriptableObject
        {
            PixelArt.EnsureFolder(folder);
            var path = $"{folder}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
