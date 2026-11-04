using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ChickenStorm.Tests
{
    /// <summary>
    /// End-to-end play mode coverage: the real scenes are loaded and the
    /// real systems run — spawn, fire, damage, round clears, autosave,
    /// continue, retry, boss advance, victory wipe and the full reset cycle.
    /// </summary>
    public class GameplayTests
    {
        private const float Timeout = 20f;

        [TearDown]
        public void Teardown()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null) Object.Destroy(GameManager.Instance.gameObject);
            if (AudioDirector.Instance != null) Object.Destroy(AudioDirector.Instance.gameObject);
            ObjectPool.ClearRegistry();
        }

        // ------------------------------------------------------------------ helpers

        private static IEnumerator LoadScene(string name)
        {
            SceneManager.LoadScene(name);
            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until &&
                   (SceneManager.GetActiveScene().name != name ||
                    GameObject.Find("Bootstrap") == null && name == "MainMenu"))
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
        }

        private static IEnumerator StartNewGame()
        {
            yield return LoadScene("MainMenu");
            var gm = GameManager.Instance;
            Assert.IsNotNull(gm);
            gm.NewGame();

            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level1")
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
        }

        private static IEnumerator WaitUntil(System.Func<bool> condition, float seconds = Timeout)
        {
            var until = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < until && !condition())
            {
                yield return null;
            }

            Assert.IsTrue(condition(), "condition timed out");
        }

        private static ShipControls FindShipControls()
        {
            return Object.FindObjectOfType<ShipControls>();
        }

        // ------------------------------------------------------------------ tests

        [UnityTest]
        public IEnumerator MainMenu_Starts_In_Menu_Phase()
        {
            yield return LoadScene("MainMenu");
            Assert.IsNotNull(GameManager.Instance);
            Assert.AreEqual(GamePhase.Menu, GameManager.Instance.Phase);
        }

        [UnityTest]
        public IEnumerator NewGame_Loads_Level1_And_Writes_Save()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;
            Assert.AreEqual(GamePhase.Playing, gm.Phase);
            Assert.AreEqual(0, gm.LevelIndex);
            Assert.AreEqual(1, gm.Round);
            Assert.IsTrue(SaveSystem.Exists());
            Assert.AreEqual(1, SaveSystem.Read().round);
        }

        [UnityTest]
        public IEnumerator Ship_Fires_Bullets_While_Fire_Is_Held()
        {
            yield return StartNewGame();
            var controls = FindShipControls();
            Assert.IsNotNull(controls);
            controls.SimulateFire = true;

            yield return new WaitForSeconds(0.5f);
            controls.SimulateFire = false;

            Assert.IsNotEmpty(Object.FindObjectsOfType<Bullet>(), "firing must launch pooled bullets");
        }

        [UnityTest]
        public IEnumerator Ship_Stays_Inside_Screen_Bounds()
        {
            yield return StartNewGame();
            var controls = FindShipControls();
            controls.SimulatedMove = Vector2.left;
            yield return new WaitForSeconds(2.5f);
            controls.SimulatedMove = Vector2.zero;

            var ship = controls.transform.position;
            Assert.GreaterOrEqual(ship.x, -10f);
            Assert.GreaterOrEqual(ship.y, -5.5f);
        }

        [UnityTest]
        public IEnumerator Damage_Lowers_Power_And_Loses_Lives()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;
            var health = Object.FindObjectOfType<ShipHealth>();

            gm.UpgradePower();
            gm.UpgradePower();
            Assert.AreEqual(3, gm.PowerLevel);

            health.TakeDamage();
            Assert.AreEqual(2, gm.PowerLevel, "a hit costs one weapon step");
            Assert.AreEqual(2, gm.Lives);

            health.ResetState();
            health.TakeDamage();
            Assert.AreEqual(1, gm.PowerLevel);
            Assert.AreEqual(1, gm.Lives);

            health.ResetState();
            health.TakeDamage();
            Assert.AreEqual(1, gm.PowerLevel, "power never falls below the basic single shot");
        }

        [UnityTest]
        public IEnumerator Round_Clear_AutoSaves_And_Advances()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;

            yield return WaitUntil(() => Object.FindObjectsOfType<EnemyChicken>().Length >= 10);

            foreach (var chicken in Object.FindObjectsOfType<EnemyChicken>())
            {
                chicken.Kill(false);
            }

            yield return WaitUntil(() => gm.Round == 2);
            Assert.AreEqual(2, SaveSystem.Read().round, "round end must autosave");
        }

        [UnityTest]
        public IEnumerator Missile_Bomb_Clears_Eggs_And_Consumes_Ammo()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;

            yield return WaitUntil(() => Object.FindObjectsOfType<EnemyChicken>().Length >= 8);
            foreach (var chicken in Object.FindObjectsOfType<EnemyChicken>())
            {
                chicken.LayEgg();
            }

            Assert.IsNotEmpty(Object.FindObjectsOfType<EggProjectile>());

            var launcher = Object.FindObjectOfType<MissileLauncher>();
            Assert.AreEqual(2, gm.Missiles);
            launcher.Detonate(Vector2.zero);

            Assert.AreEqual(1, gm.Missiles);
            Assert.IsEmpty(Object.FindObjectsOfType<EggProjectile>(), "the bomb clears every egg");
        }

        [UnityTest]
        public IEnumerator Pause_Overlay_Shows_And_Hides_Again()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;

            Assert.IsEmpty(Object.FindObjectsOfType<PausePanel>(), "the overlay starts hidden");

            gm.TogglePause();
            yield return null;
            Assert.AreEqual(GamePhase.Paused, gm.Phase);
            Assert.IsNotEmpty(Object.FindObjectsOfType<PausePanel>(), "pausing puts the overlay on screen");

            gm.Resume();
            yield return null;
            Assert.IsEmpty(Object.FindObjectsOfType<PausePanel>(), "resuming hides it again");

            // the second pause is the point: a panel that unhooks itself while
            // hiding can never be shown again
            gm.TogglePause();
            yield return null;
            Assert.IsNotEmpty(Object.FindObjectsOfType<PausePanel>(), "pause works more than once");

            // The spec keeps restart and manual saving out of this menu.
            var panel = Object.FindObjectOfType<PausePanel>();
            Assert.IsNotNull(panel.transform.Find("Resume"), "resume button exists");
            Assert.IsNotNull(panel.transform.Find("Menu"), "main menu button exists");
            Assert.IsNull(panel.transform.Find("Restart"), "the pause menu must not offer a restart");

            gm.Resume();
            yield return null;
        }

        [UnityTest]
        public IEnumerator GameOver_Overlay_Is_Shown()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;

            while (gm.Lives > 0)
            {
                gm.LoseLife();
            }

            yield return null;
            Assert.AreEqual(GamePhase.GameOver, gm.Phase);
            Assert.IsNotEmpty(Object.FindObjectsOfType<GameOverPanel>(), "defeat shows the game over screen");
        }

        [UnityTest]
        public IEnumerator GameOver_Saves_LevelStart_And_Retry_Restarts_It()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;

            yield return WaitUntil(() => Object.FindObjectsOfType<EnemyChicken>().Length >= 8);
            foreach (var chicken in Object.FindObjectsOfType<EnemyChicken>())
            {
                chicken.Kill(false);
            }

            yield return WaitUntil(() => gm.Round == 2);

            while (gm.Lives > 0)
            {
                gm.LoseLife();
            }

            Assert.AreEqual(GamePhase.GameOver, gm.Phase);
            var saved = SaveSystem.Read();
            Assert.AreEqual(1, saved.round, "game over rewinds the save to the level start round");

            gm.Retry();
            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level1")
            {
                yield return null;
            }

            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1, gm.Round);
            Assert.AreEqual(3, gm.Lives);
            Assert.AreEqual(1, gm.PowerLevel);
            Assert.IsTrue(gm.Score > 0, "retry keeps the run score");
        }

        [UnityTest]
        public IEnumerator Continue_Restores_Saved_Progress()
        {
            yield return LoadScene("MainMenu");
            var gm = GameManager.Instance;

            SaveSystem.Write(new SaveData(1, 5, 5000, 2, 3, 2, 0.34f));
            gm.ContinueGame();

            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level2")
            {
                yield return null;
            }

            Assert.AreEqual("Level2", SceneManager.GetActiveScene().name);
            Assert.AreEqual(5000, gm.Score);
            Assert.AreEqual(5, gm.Round);
            Assert.AreEqual(2, gm.Lives, "saved lives must come back");
            Assert.AreEqual(3, gm.Missiles);
            Assert.AreEqual(2, gm.PowerLevel);
            Assert.AreEqual(0.34f, gm.FoodProgress, 0.001f, "saved food meter must come back");
        }

        [UnityTest]
        public IEnumerator Boss_Fight_Advances_To_Next_Stage()
        {
            yield return LoadScene("MainMenu");
            var gm = GameManager.Instance;

            SaveSystem.Write(new SaveData(0, 5, 1000, 3, 2, 1, 0f));
            gm.ContinueGame();

            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level1")
            {
                yield return null;
            }

            yield return WaitUntil(() => Object.FindObjectOfType<BossController>() != null);
            var boss = Object.FindObjectOfType<BossController>();
            Assert.Greater(boss.MaxHealth, 1);
            Assert.GreaterOrEqual(boss.Health, boss.MaxHealth / 2, "boss starts healthy");

            boss.Hit(99999);

            until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level2")
            {
                yield return null;
            }

            Assert.AreEqual("Level2", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1, gm.LevelIndex);
            Assert.AreEqual(1, gm.Round);
            Assert.AreEqual(1, SaveSystem.Read().levelIndex);
        }

        [UnityTest]
        public IEnumerator Victory_Deletes_The_Save()
        {
            yield return StartNewGame();
            Assert.IsTrue(SaveSystem.Exists());

            GameManager.Instance.Victory();
            Assert.AreEqual(GamePhase.Victory, GameManager.Instance.Phase);
            Assert.IsFalse(SaveSystem.Exists(), "victory wipes the save for a clean restart");
            Assert.IsNotEmpty(Object.FindObjectsOfType<VictoryPanel>(), "victory shows the victory screen");
        }

        [UnityTest]
        public IEnumerator Full_Reset_Cycle_NewGame_After_Quit()
        {
            yield return StartNewGame();
            var gm = GameManager.Instance;
            gm.AddScore(700);

            yield return WaitUntil(() => Object.FindObjectsOfType<EnemyChicken>().Length >= 8);
            foreach (var chicken in Object.FindObjectsOfType<EnemyChicken>())
            {
                chicken.Kill(false);
            }

            yield return WaitUntil(() => gm.Round == 2);

            gm.QuitToMenu();
            var until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "MainMenu")
            {
                yield return null;
            }

            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.IsTrue(SaveSystem.Exists(), "quitting mid-run saves progress");

            gm.NewGame();
            until = Time.realtimeSinceStartup + Timeout;
            while (Time.realtimeSinceStartup < until && SceneManager.GetActiveScene().name != "Level1")
            {
                yield return null;
            }

            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
            Assert.AreEqual(0, gm.Score, "new game starts clean");
            Assert.AreEqual(1, gm.Round);
            Assert.AreEqual(3, gm.Lives);
            Assert.AreEqual(1, gm.PowerLevel);

            yield return new WaitForSeconds(1f);
            Assert.IsNotEmpty(Object.FindObjectsOfType<EnemyChicken>(),
                "the fresh run spawns its first flock");
        }
    }
}
