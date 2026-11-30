using UnityEngine;
using Farm.Core;
using Farm.TimeSystem;

namespace Farm.Climate
{
    /// <summary>
    /// Quyết định thời tiết từng ngày. Chốt thời tiết ngày mai ở OnDayEnding (trước khi sang ngày),
    /// để tới OnNewDay mọi hệ thống khác đã biết sẵn hôm nay mưa hay nắng.
    /// </summary>
    public class WeatherManager : MonoBehaviour
    {
        public static WeatherManager Instance { get; private set; }

        [Header("Xác suất mưa theo mùa (0 = không bao giờ, 1 = luôn luôn)")]
        [SerializeField, Range(0f, 1f)] private float springRain = 0.25f;
        [SerializeField, Range(0f, 1f)] private float summerRain = 0.15f;
        [SerializeField, Range(0f, 1f)] private float autumnRain = 0.20f;
        [SerializeField, Range(0f, 1f)] private float winterRain = 0f;

        public WeatherType Current { get; private set; } = WeatherType.Sunny;
        public bool IsRaining => Current == WeatherType.Rainy;

        private bool forceRainNext;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable()
        {
            GameEvents.OnDayEnding += RollNextDay;
            GameEvents.OnNewDay += HandleNewDay;
        }

        private void OnDisable()
        {
            GameEvents.OnDayEnding -= RollNextDay;
            GameEvents.OnNewDay -= HandleNewDay;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        // Phát trạng thái ban đầu để hiệu ứng và chữ đồng bộ ngay khi vào game.
        private void Start() => GameEvents.RaiseWeatherChanged(Current);

        private void Update()
        {
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Input.GetKeyDown(KeyCode.R))
            {
                forceRainNext = true;
                Debug.Log("Ngày mai sẽ mưa (phím thử R).");
            }
        #endif
        }

        private void RollNextDay()
        {
            var tm = TimeManager.Instance;
            float chance = tm != null ? ChanceFor(tm.SeasonOfNextDay) : 0f;

            bool rain = forceRainNext || Random.value < chance;
            forceRainNext = false;
            Current = rain ? WeatherType.Rainy : WeatherType.Sunny;
        }

        private void HandleNewDay(int day, Season season, int year) =>
            GameEvents.RaiseWeatherChanged(Current);

        /// <summary>Dùng khi tải game: đặt thời tiết mà không tưới hay làm gì thêm.</summary>
        public void SetWeather(WeatherType type)
        {
            Current = type;
            GameEvents.RaiseWeatherChanged(Current);
        }

        private float ChanceFor(Season s) => s switch
        {
            Season.Spring => springRain,
            Season.Summer => summerRain,
            Season.Autumn => autumnRain,
            Season.Winter => winterRain,
            _ => 0f
        };
    }
}