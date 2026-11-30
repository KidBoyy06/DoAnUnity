using UnityEngine;
using Farm.Core;

namespace Farm.TimeSystem
{
    /// <summary>HUD tạm để debug. Xóa khi đã có UI thật.</summary>
    public class TimeDebugHUD : MonoBehaviour
    {
        private string text = "";

        private void OnEnable() => GameEvents.OnTimeChanged += OnTime;
        private void OnDisable() => GameEvents.OnTimeChanged -= OnTime;

        private void OnTime(int h, int m)
        {
            var tm = TimeManager.Instance;
            text = $"Năm {tm.Year} | {tm.CurrentSeason} {tm.Day} | {h % 24:00}:{m:00}";
        }

        private void Update()
        {
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (Input.GetKeyDown(KeyCode.N)) TimeManager.Instance.EndDay();
                if (Input.GetKeyDown(KeyCode.Y)) TimeManager.Instance.DebugSkipSeason();
                Time.timeScale = Input.GetKey(KeyCode.M) ? 20f : 1f;
            #endif
        }

        private void OnGUI() => GUI.Label(new Rect(10, 10, 400, 30), text);
    }
}