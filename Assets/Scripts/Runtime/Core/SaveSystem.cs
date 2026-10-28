using System;
using UnityEngine;

namespace ChickenStorm
{
    [Serializable]
    public class SaveData
    {
        public int levelIndex;
        public int round;
        public int score;
        public int missiles;
        public int powerLevel;

        public SaveData() { }

        public SaveData(int levelIndex, int round, int score, int missiles, int powerLevel)
        {
            this.levelIndex = levelIndex;
            this.round = round;
            this.score = score;
            this.missiles = missiles;
            this.powerLevel = powerLevel;
        }
    }

    /// <summary>
    /// JSON persistence in Application.persistentDataPath/savedata.json.
    /// </summary>
    public static class SaveSystem
    {
        public const string FileName = "savedata.json";

        public static string Path
        {
            get
            {
                var overridePath = Environment.GetEnvironmentVariable("CHICKENSTORM_SAVE_PATH");
                return string.IsNullOrEmpty(overridePath)
                    ? System.IO.Path.Combine(Application.persistentDataPath, FileName)
                    : overridePath;
            }
        }

        public static bool Exists() => System.IO.File.Exists(Path);

        public static void Write(SaveData data)
        {
            try
            {
                System.IO.File.WriteAllText(Path, JsonUtility.ToJson(data, true));
            }
            catch (Exception e)
            {
                Debug.LogWarning("save failed: " + e.Message);
            }
        }

        public static SaveData Read()
        {
            if (!Exists()) return null;
            try
            {
                return JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(Path));
            }
            catch (Exception e)
            {
                Debug.LogWarning("save unreadable: " + e.Message);
                return null;
            }
        }

        public static void Delete()
        {
            if (Exists()) System.IO.File.Delete(Path);
        }
    }
}
