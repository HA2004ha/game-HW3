using NUnit.Framework;
using UnityEngine;

namespace ChickenStorm.Tests
{
    public class SaveSystemTests
    {
        [TearDown]
        public void Cleanup()
        {
            SaveSystem.Delete();
        }

        [Test]
        public void Write_Read_RoundTrips_AllFields()
        {
            var data = new SaveData(levelIndex: 2, round: 7, score: 12345, lives: 2, missiles: 4,
                powerLevel: 3, food: 0.68f);
            SaveSystem.Write(data);

            Assert.IsTrue(SaveSystem.Exists());
            var loaded = SaveSystem.Read();
            Assert.IsNotNull(loaded);
            Assert.AreEqual(2, loaded.levelIndex);
            Assert.AreEqual(7, loaded.round);
            Assert.AreEqual(12345, loaded.score);
            Assert.AreEqual(2, loaded.lives);
            Assert.AreEqual(4, loaded.missiles);
            Assert.AreEqual(3, loaded.powerLevel);
            Assert.AreEqual(0.68f, loaded.food, 0.001f);
        }

        [Test]
        public void Delete_RemovesSave()
        {
            SaveSystem.Write(new SaveData(0, 1, 100, 3, 2, 1, 0f));
            SaveSystem.Delete();
            Assert.IsFalse(SaveSystem.Exists());
            Assert.IsNull(SaveSystem.Read());
        }

        [Test]
        public void SaveFile_Is_Json_InPersistentPath()
        {
            SaveSystem.Write(new SaveData(1, 3, 900, 2, 2, 2, 0.34f));
            var text = System.IO.File.ReadAllText(SaveSystem.Path);
            StringAssert.Contains("\"round\": 3", text.Replace("\n", " ").Replace("  ", " "));
            StringAssert.Contains("levelIndex", text);
            StringAssert.Contains("lives", text);
            StringAssert.Contains("food", text);
            Assert.IsTrue(SaveSystem.Path.EndsWith("savedata.json"));
        }
    }

    public class RulesTests
    {
        [Test]
        public void KillScore_MatchesBreed()
        {
            Assert.AreEqual(100, GameRules.KillScore(ChickenKind.Layer));
            Assert.AreEqual(300, GameRules.KillScore(ChickenKind.Mecha));
            Assert.AreEqual(50, GameRules.KillScore(ChickenKind.Helper));
        }

        [Test]
        public void PowerLevel_Never_ExceedsMax()
        {
            Assert.AreEqual(3, GameRules.MaxPowerLevel);
        }

        [Test]
        public void Every_Stage_Fields_A_Dive_Bomb_Round()
        {
            for (var i = 1; i <= 3; i++)
            {
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelDataSO>(
                    "Assets/Data/Levels/Level" + i + ".asset");
                Assert.IsNotNull(level, "stage " + i + " data asset must exist");

                var diveRounds = 0;
                foreach (var wave in level.waves)
                {
                    if (wave != null && wave.fire == FirePattern.DiveBomb) diveRounds++;
                }

                Assert.GreaterOrEqual(diveRounds, 1, "stage " + i + " must field a dive-only round");
            }
        }

        [Test]
        public void Every_Weapon_Tier_Declares_Its_Projectile()
        {
            for (var i = 1; i <= 3; i++)
            {
                var weapon = UnityEditor.AssetDatabase.LoadAssetAtPath<WeaponDataSO>(
                    "Assets/Data/Weapons/Weapon" + i + ".asset");
                Assert.IsNotNull(weapon, "weapon " + i + " data asset must exist");
                Assert.IsNotNull(weapon.projectilePrefab,
                    "weapon " + i + " must carry its own bullet prefab");
                Assert.IsNotNull(weapon.projectileSprite,
                    "weapon " + i + " must carry the sprite its bullet draws");
            }
        }
    }

    public class ObjectPoolTests
    {
        private GameObject prefab;

        [SetUp]
        public void Build()
        {
            prefab = new GameObject("pool-sample");
            prefab.AddComponent<PooledBehaviourProbe>();
        }

        [TearDown]
        public void Teardown()
        {
            Object.DestroyImmediate(prefab);
            ObjectPool.ClearRegistry();
            var root = GameObject.Find("ObjectPools");
            if (root != null) Object.DestroyImmediate(root);
        }

        [Test]
        public void Warm_Then_Get_Reuses_Instances()
        {
            var pool = ObjectPool.For(prefab);
            pool.Warm(4);
            Assert.AreEqual(4, pool.IdleCount);

            var a = pool.Get(Vector3.zero, Quaternion.identity);
            Assert.AreEqual(3, pool.IdleCount);
            Assert.IsTrue(a.activeSelf);

            pool.Release(a);
            Assert.AreEqual(4, pool.IdleCount);
            Assert.IsFalse(a.activeSelf);

            var b = pool.Get(Vector3.zero, Quaternion.identity);
            Assert.AreSame(a, b, "pool must hand back the same instance, never instantiate");
        }

        [Test]
        public void Releasing_Twice_Does_Not_Duplicate_The_Pool_Entry()
        {
            var pool = ObjectPool.For(prefab);
            pool.Warm(3);

            var a = pool.Get(Vector3.zero, Quaternion.identity);
            var b = pool.Get(Vector3.zero, Quaternion.identity);
            Assert.AreNotSame(a, b);

            // A spawner that still holds the reference can retire an object a
            // second time when the next round clears the field.
            pool.Release(a);
            pool.Release(a);
            Assert.AreEqual(2, pool.IdleCount, "a retired instance occupies one free slot only");

            var first = pool.Get(Vector3.zero, Quaternion.identity);
            var second = pool.Get(Vector3.zero, Quaternion.identity);
            Assert.AreNotSame(first, second, "consecutive slots must get distinct instances");
        }

        private sealed class PooledBehaviourProbe : PooledBehaviour
        {
        }
    }
}
