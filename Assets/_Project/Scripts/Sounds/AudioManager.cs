using UnityEngine;
using Farm.Core;
using Farm.Menus;
using Farm.Player;
using Farm.Shop;
using Farm.TimeSystem;

namespace Farm.Sounds
{
    /// <summary>
    /// Phát âm thanh bằng cách NGHE sự kiện, không script nào khác phải gọi nó.
    /// Ô nào để trống thì im lặng, không gây lỗi.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Âm lượng")]
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float rainVolume = 0.5f;

        [Header("Nhạc nền theo mùa (lặp)")]
        [SerializeField] private AudioClip springMusic;
        [SerializeField] private AudioClip summerMusic;
        [SerializeField] private AudioClip autumnMusic;
        [SerializeField] private AudioClip winterMusic;

        [Header("Tiếng mưa (lặp)")]
        [SerializeField] private AudioClip rainLoop;

        [Header("Hiệu ứng (có thể gán nhiều file, sẽ chọn ngẫu nhiên)")]
        [SerializeField] private AudioClip[] till;        // Cuốc đất
        [SerializeField] private AudioClip[] water;       // Tưới
        [SerializeField] private AudioClip[] plant;       // Gieo hạt
        [SerializeField] private AudioClip[] harvest;     // Thu hoạch
        [SerializeField] private AudioClip[] chop;        // Đánh cây/đá (chưa vỡ)
        [SerializeField] private AudioClip[] breakNode;   // Cây đổ/đá vỡ
        [SerializeField] private AudioClip[] coin;        // Mua bán
        [SerializeField] private AudioClip[] select;      // Đổi ô Hotbar
        [SerializeField] private AudioClip[] footstep;    // Bước chân
        [SerializeField, Min(0.1f)] private float stepInterval = 0.35f;

        private AudioSource music, rain, sfx;
        private PlayerMovement player;
        private float stepTimer;
        private float rainTarget;
        private int lastMoney = -1;
        private AudioClip currentMusic;
        private bool muted;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            // Tự tạo 3 nguồn phát, không cần gắn tay.
            music = NewSource(true);
            rain = NewSource(true);
            sfx = NewSource(false);
            rain.volume = 0f;
        }

        private AudioSource NewSource(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            return s;
        }

        private void OnEnable()
        {
            GameEvents.OnTileTilled += OnTill;
            GameEvents.OnTileWatered += OnWater;
            GameEvents.OnCropPlanted += OnPlant;
            GameEvents.OnCropHarvested += OnHarvest;
            GameEvents.OnResourceHit += OnHit;
            GameEvents.OnResourceBroken += OnBreak;
            GameEvents.OnMoneyChanged += OnMoney;
            GameEvents.OnSelectedSlotChanged += OnSelect;
            GameEvents.OnWeatherChanged += OnWeather;
            GameEvents.OnNewDay += OnNewDay;
        }

        private void OnDisable()
        {
            GameEvents.OnTileTilled -= OnTill;
            GameEvents.OnTileWatered -= OnWater;
            GameEvents.OnCropPlanted -= OnPlant;
            GameEvents.OnCropHarvested -= OnHarvest;
            GameEvents.OnResourceHit -= OnHit;
            GameEvents.OnResourceBroken -= OnBreak;
            GameEvents.OnMoneyChanged -= OnMoney;
            GameEvents.OnSelectedSlotChanged -= OnSelect;
            GameEvents.OnWeatherChanged -= OnWeather;
            GameEvents.OnNewDay -= OnNewDay;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start() => player = FindFirstObjectByType<PlayerMovement>();

        private void Update()
        {
            // F8: bật/tắt toàn bộ âm thanh
            if (Input.GetKeyDown(KeyCode.O))
            {
                muted = !muted;
                AudioListener.volume = muted ? 0f : 1f;
            }

            music.volume = musicVolume;

            // Tiếng mưa nhỏ dần / to dần cho mượt
            rain.volume = Mathf.MoveTowards(rain.volume, rainTarget * rainVolume, Time.unscaledDeltaTime * 0.6f);
            if (rain.volume <= 0.001f && rainTarget == 0f && rain.isPlaying) rain.Stop();

            UpdateFootsteps();
        }

        private void UpdateFootsteps()
        {
            bool blocked = SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen;
            if (player == null || blocked || !player.IsMoving) { stepTimer = 0f; return; }

            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                Play(footstep, 0.5f);
                stepTimer = stepInterval;
            }
        }

        // ---------- Nhận sự kiện ----------
        private void OnTill(Vector3Int c) => Play(till);
        private void OnWater(Vector3Int c) => Play(water);
        private void OnPlant(Vector3Int c) => Play(plant);
        private void OnHarvest(Vector3Int c) => Play(harvest);
        private void OnHit(Vector3Int c) => Play(chop);
        private void OnBreak(Vector3Int c) => Play(breakNode);
        private void OnSelect(int i) => Play(select, 0.6f);

        private void OnMoney(int money)
        {
            // Lần đầu (lúc vào game) chỉ ghi nhớ, không phát tiếng.
            if (lastMoney >= 0 && money != lastMoney) Play(coin);
            lastMoney = money;
        }

        private void OnWeather(WeatherType type)
        {
            rainTarget = type == WeatherType.Rainy ? 1f : 0f;
            if (rainTarget > 0f && rainLoop != null && !rain.isPlaying)
            {
                rain.clip = rainLoop;
                rain.Play();
            }
        }

        private void OnNewDay(int day, Season season, int year)
        {
            AudioClip next = season switch
            {
                Season.Spring => springMusic,
                Season.Summer => summerMusic,
                Season.Autumn => autumnMusic,
                Season.Winter => winterMusic,
                _ => null
            };
            if (next == currentMusic) return;   // Cùng mùa thì để nhạc chạy tiếp

            currentMusic = next;
            music.Stop();
            music.clip = next;
            if (next != null) music.Play();
        }

        private void Play(AudioClip[] clips, float volume = 1f)
        {
            if (clips == null || clips.Length == 0) return;
            var clip = clips[Random.Range(0, clips.Length)];
            if (clip != null) sfx.PlayOneShot(clip, volume * sfxVolume);
        }
    }
}