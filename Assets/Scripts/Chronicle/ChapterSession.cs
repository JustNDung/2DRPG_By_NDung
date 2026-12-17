using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ashfall
{
    public static class ChapterSession
    {
        private const string Progress = "Ashfall.Chapters.Cleared";
        public static int Current { get; private set; } = -1;
        public static int Room { get; internal set; }
        public static bool Active => Current >= 0;
        public static bool Recall => Current == (int)Trial.Recall;
        public static int Cleared => Mathf.Clamp(PlayerPrefs.GetInt(Progress, 0), 0, Chronicle.Levels.Length);
        public static int Available => Mathf.Min(Cleared, Chronicle.Levels.Length - 1);
        public static bool Blocking { get; internal set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Current = -1;
            Room = 0;
            Blocking = false;
        }

        public static void Enter(int stage)
        {
            if (stage < 0 || stage > Available) return;
            Current = stage;
            Room = 0;
            Retry();
        }

        public static void Retry()
        {
            Blocking = false;
            Time.timeScale = 1;
            SceneManager.LoadScene("MainScene");
        }

        public static void Complete()
        {
            if (!Active) return;
            PlayerPrefs.SetInt(Progress, Mathf.Max(Cleared, Current + 1));
            PlayerPrefs.Save();
        }

        public static void Leave()
        {
            Reset();
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu");
        }

        public static GameData StartingData()
        {
            var data = new GameData();
            foreach (string key in Chronicle.Skills(Current)) data.skillTree[key] = true;
            return data;
        }
    }
}
