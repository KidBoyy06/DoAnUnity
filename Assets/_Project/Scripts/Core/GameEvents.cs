using System;
using UnityEngine;
using Farm.Core;

namespace Farm.Core
{
    /// <summary>
    /// Hub sự kiện tĩnh. Manager nào cần báo thì Invoke, manager nào cần nghe thì đăng ký.
    /// LƯU Ý: luôn hủy đăng ký (-=) trong OnDisable để tránh memory leak / lỗi null.
    /// </summary>
    public static class GameEvents
    {
        // ---- Thời gian ----
        public static event Action OnDayEnding;                 // Trước khi sang ngày (cây đọc trạng thái nước)
        public static event Action<int, Season, int> OnNewDay;  // (ngày, mùa, năm)
        public static event Action<Season> OnSeasonChanged;

        // ---- Lưới / Đất ----
        public static event Action<Vector3Int> OnTileTilled;
        public static event Action<Vector3Int> OnTileWatered;

        // ---- Cây trồng ----
        public static event Action<Vector3Int> OnCropPlanted;
        public static event Action<Vector3Int> OnCropHarvested;

        // ---- Helper Raise: chỉ lớp sở hữu nên gọi, tránh lặp ?.Invoke khắp nơi ----
        public static void RaiseDayEnding() => OnDayEnding?.Invoke();
        public static void RaiseNewDay(int d, Season s, int y) => OnNewDay?.Invoke(d, s, y);
        public static void RaiseSeasonChanged(Season s) => OnSeasonChanged?.Invoke(s);
        public static void RaiseTileTilled(Vector3Int c) => OnTileTilled?.Invoke(c);
        public static void RaiseTileWatered(Vector3Int c) => OnTileWatered?.Invoke(c);
        public static void RaiseCropPlanted(Vector3Int c) => OnCropPlanted?.Invoke(c);
        public static void RaiseCropHarvested(Vector3Int c) => OnCropHarvested?.Invoke(c);
        // ---- Thời gian (thêm vào mục Thời gian) ----
        public static event Action<int, int> OnTimeChanged;   // (giờ, phút) - mỗi phút game
        public static void RaiseTimeChanged(int h, int m) => OnTimeChanged?.Invoke(h, m);
        // ---- Túi đồ ----
        public static event Action OnInventoryChanged;       // Có ô nào đó thay đổi
        public static event Action<int> OnSelectedSlotChanged; // Đổi ô đang cầm (chỉ số 0..8)
        public static void RaiseInventoryChanged() => OnInventoryChanged?.Invoke();
        public static void RaiseSelectedSlotChanged(int i) => OnSelectedSlotChanged?.Invoke(i);
        // ---- Thể lực ----
        public static event Action<float, float> OnStaminaChanged; // (hiện tại, tối đa)
        public static void RaiseStaminaChanged(float cur, float max) => OnStaminaChanged?.Invoke(cur, max);
        // ---- Hết giờ trong ngày (2:00 sáng) ----
        public static event Action OnTimeUp;
        public static void RaiseTimeUp() => OnTimeUp?.Invoke();
        // ---- Tiền ----
        public static event Action<int> OnMoneyChanged;
        public static void RaiseMoneyChanged(int money) => OnMoneyChanged?.Invoke(money);
        // ---- Thời tiết ----
        public static event Action<WeatherType> OnWeatherChanged;
        public static void RaiseWeatherChanged(WeatherType w) => OnWeatherChanged?.Invoke(w);
        public static event Action<Vector3Int> OnResourceBroken;
        public static void RaiseResourceBroken(Vector3Int c) => OnResourceBroken?.Invoke(c);
        public static event Action<Vector3Int> OnResourceHit;   // Đánh trúng cây/đá nhưng chưa vỡ
        public static void RaiseResourceHit(Vector3Int c) => OnResourceHit?.Invoke(c);
    }
}