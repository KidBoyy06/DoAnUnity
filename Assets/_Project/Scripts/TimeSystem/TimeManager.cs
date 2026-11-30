using UnityEngine;
using Farm.Core;

namespace Farm.TimeSystem
{
    /// <summary>
    /// Nguồn sự thật DUY NHẤT về thời gian trong game.
    /// - Chạy đồng hồ bằng Time.deltaTime (nên tự dừng khi pause bằng Time.timeScale = 0).
    /// - Không biết gì về cây, đất hay ánh sáng: chỉ phát sự kiện.
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        [Header("Tốc độ")]
        [Tooltip("Bao nhiêu giây THỰC = 1 phút GAME. 0.7 ~ kiểu Stardew (7 giây = 10 phút).")]
        [SerializeField, Min(0.01f)] private float realSecondsPerGameMinute = 0.7f;

        [Header("Cấu hình ngày")]
        [SerializeField, Range(0, 12)] private int dayStartHour = 6;
        [Tooltip("Giờ kết thúc ngày. 26 = 2:00 sáng hôm sau, sau đó bắt buộc ngủ.")]
        [SerializeField, Range(18, 30)] private int dayEndHour = 26;
        [SerializeField, Min(1)] private int daysPerSeason = 28;

        [Header("Khởi tạo")]
        [SerializeField] private bool startPaused;

        // Thứ tự mùa. Dùng mảng để vòng lặp Xuân -> Hạ -> Thu -> Đông -> Xuân.
        private static readonly Season[] SeasonOrder =
            { Season.Spring, Season.Summer, Season.Autumn, Season.Winter };

        private int seasonIndex;
        private float timer;

        // ---- Trạng thái (chỉ đọc từ bên ngoài) ----
        public int Year { get; private set; } = 1;
        public int Day { get; private set; } = 1;
        public int Hour { get; private set; }
        public int Minute { get; private set; }
        public bool IsPaused { get; private set; }
        public Season CurrentSeason => SeasonOrder[seasonIndex];

        /// <summary>Giờ hiển thị 0-23 (26:00 -> 2:00).</summary>
        public int DisplayHour => Hour % 24;

        /// <summary>
        /// Thời điểm trong ngày dạng 0..1 (0 = 0:00, 0.5 = 12:00).
        /// Có tính cả phần lẻ giữa 2 phút game nên ánh sáng đổi mượt, không bị giật.
        /// </summary>
        public float TimeOfDay01
        {
            get
            {
                float fractionOfMinute = timer / realSecondsPerGameMinute;
                float minutes = DisplayHour * 60 + Minute + fractionOfMinute;
                return (minutes / 1440f) % 1f;
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            Hour = dayStartHour;
            Minute = 0;
            IsPaused = startPaused;
        }

        private void Start()
        {
            // Phát trạng thái ban đầu để UI/ánh sáng đồng bộ ngay khi vào game.
            GameEvents.RaiseTimeChanged(Hour, Minute);
            GameEvents.RaiseNewDay(Day, CurrentSeason, Year);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (IsPaused) return;

            timer += Time.deltaTime;

            // while: nếu frame lag, timer có thể đủ cho nhiều phút game.
            while (timer >= realSecondsPerGameMinute)
            {
                timer -= realSecondsPerGameMinute;
                AdvanceOneMinute();

                if (IsPaused) break;      // <-- THÊM: dừng vòng lặp khi đã hết giờ
                if (timer == 0f) break;
            }
        }

        private void AdvanceOneMinute()
        {
            Minute++;
            if (Minute >= 60)
            {
                Minute = 0;
                Hour++;
            }

            GameEvents.RaiseTimeChanged(Hour, Minute);

            if (Hour >= dayEndHour)
            {
                IsPaused = true;              // Dừng đồng hồ, chờ hệ thống ngủ xử lý
                GameEvents.RaiseTimeUp();
            }
        }

        /// <summary>
        /// Gọi khi người chơi ngủ (giường) hoặc hết giờ.
        /// THỨ TỰ QUAN TRỌNG:
        ///   1) OnDayEnding : các hệ thống "chốt sổ" ngày cũ (cây đọc trạng thái nước TRƯỚC khi đất khô).
        ///   2) Cập nhật ngày/mùa/năm.
        ///   3) OnSeasonChanged (nếu có) rồi OnNewDay : các hệ thống "bắt đầu" ngày mới.
        /// </summary>
        public void EndDay()
        {
            GameEvents.RaiseDayEnding();

            Day++;
            bool seasonChanged = false;

            if (Day > daysPerSeason)
            {
                Day = 1;
                seasonIndex++;
                seasonChanged = true;

                if (seasonIndex >= SeasonOrder.Length)
                {
                    seasonIndex = 0;
                    Year++;
                }
            }

            Hour = dayStartHour;
            Minute = 0;
            timer = 0f;

            if (seasonChanged) GameEvents.RaiseSeasonChanged(CurrentSeason);
            GameEvents.RaiseNewDay(Day, CurrentSeason, Year);
            GameEvents.RaiseTimeChanged(Hour, Minute);
        }

        public void SetPaused(bool paused) => IsPaused = paused;
        public int SeasonIndex => seasonIndex;

        /// <summary>Nạp lại thời gian từ file lưu. Cố ý KHÔNG phát OnNewDay để đất không bị khô và thể lực không bị hồi.</summary>
        public void LoadState(int year, int seasonIdx, int day, int hour, int minute)
        {
            Year = Mathf.Max(1, year);
            seasonIndex = Mathf.Clamp(seasonIdx, 0, SeasonOrder.Length - 1);
            Day = Mathf.Clamp(day, 1, daysPerSeason);
            Hour = Mathf.Clamp(hour, dayStartHour, dayEndHour - 1);
            Minute = Mathf.Clamp(minute, 0, 59);
            timer = 0f;
            GameEvents.RaiseTimeChanged(Hour, Minute);
        }
        /// <summary>Mùa của NGÀY MAI (khác mùa hiện tại nếu hôm nay là ngày cuối mùa).</summary>
        public Season SeasonOfNextDay =>
            Day >= daysPerSeason ? SeasonOrder[(seasonIndex + 1) % SeasonOrder.Length] : CurrentSeason;
        /// <summary>Chỉ để thử: qua ngày liên tục cho tới khi sang mùa mới.</summary>
        public void DebugSkipSeason()
        {
            int start = seasonIndex;
            while (seasonIndex == start) EndDay();
        }
    }
}