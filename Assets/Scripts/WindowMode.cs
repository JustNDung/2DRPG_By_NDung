using UnityEngine;

namespace Ashfall
{
    public sealed class WindowMode : MonoBehaviour
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        private Vector2Int restoredSize;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            var host = new GameObject("Window controls");
            DontDestroyOnLoad(host);
            host.AddComponent<WindowMode>();
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.F11)) return;

            var display = Screen.mainWindowDisplayInfo;
            if (!Screen.fullScreen)
            {
                restoredSize = new Vector2Int(Screen.width, Screen.height);
                Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
                return;
            }

            // Leave room for the title bar when starting in fullscreen or changing monitors.
            var work = display.workArea;
            if (restoredSize.x <= 0 || restoredSize.x > work.width - 16 || restoredSize.y > work.height - 48)
            {
                int unit = Mathf.Max(1, Mathf.Min(work.width / 20, work.height / 12));
                restoredSize = new Vector2Int(16 * unit, 9 * unit);
            }
            Screen.SetResolution(restoredSize.x, restoredSize.y, FullScreenMode.Windowed);
        }
#endif
    }
}
