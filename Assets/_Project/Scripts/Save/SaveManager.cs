using System;
using System.IO;
using UnityEngine;
using Farm.Crops;
using Farm.Inventory;
using Farm.Player;
using Farm.Shop;
using Farm.Tiles;
using Farm.TimeSystem;
using Farm.Climate;
using Farm.Core;
using System.Collections;
using Farm.Menus;

namespace Farm.Save
{
    /// <summary>F5 = lưu, F9 = tải. Chỉ gom dữ liệu từ các Manager, không chứa luật chơi.</summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        [Tooltip("Bật: tự tải file lưu (nếu có) khi vào game. Khi đang thử nghiệm nên tắt.")]
        [SerializeField] private bool loadOnStart = false;

        private string message = "";
        private float messageUntil;

        private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");
        public static bool SaveExists => File.Exists(FilePath);
        public bool HasSave => SaveExists;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private IEnumerator Start()
        {
            yield return null;   // Đợi 1 khung hình để mọi Manager khởi tạo xong
            bool wantContinue = GameStartRequest.Continue;
            GameStartRequest.Continue = false;
            if ((loadOnStart || wantContinue) && HasSave) Load();
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.F9)) Load();
        }

        // ================= LƯU =================
        public void Save()
        {
            try
            {
                var data = new SaveData();

                var tm = TimeManager.Instance;
                data.year = tm.Year;
                data.seasonIndex = tm.SeasonIndex;
                data.day = tm.Day;
                data.hour = tm.Hour;
                data.minute = tm.Minute;

                data.money = MoneyManager.Instance.Money;
                data.stamina = StaminaSystem.Instance.Current;
                if (WeatherManager.Instance != null) data.weather = (int)WeatherManager.Instance.Current;

                var player = FindFirstObjectByType<PlayerMovement>();
                if (player != null)
                {
                    data.playerX = player.transform.position.x;
                    data.playerY = player.transform.position.y;
                }

                var inv = InventoryManager.Instance;
                data.selectedSlot = inv.SelectedIndex;
                for (int i = 0; i < inv.TotalSlots; i++)
                {
                    var s = inv.GetSlot(i);
                    if (s == null) continue;
                    data.slots.Add(new SlotSave { index = i, itemName = s.Item.name, count = s.Count });
                }

                foreach (var kv in GridManager.Instance.AllSoil)
                    data.soil.Add(new SoilSave { x = kv.Key.x, y = kv.Key.y, state = (int)kv.Value });

                foreach (var kv in CropManager.Instance.AllCrops)
                {
                    var c = kv.Value;
                    data.crops.Add(new CropSave
                    {
                        x = kv.Key.x,
                        y = kv.Key.y,
                        cropName = c.Data.name,
                        stage = c.StageIndex,
                        daysInStage = c.DaysInCurrentStage,
                        daysWithoutWater = c.DaysWithoutWater
                    });
                }

                File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
                Debug.Log($"Đã lưu game: {FilePath}");
                Toast("Đã lưu game");
            }
            catch (Exception e)
            {
                Debug.LogError("Lưu game thất bại: " + e);
                Toast("Lưu game thất bại!");
            }
        }

        // ================= TẢI =================
        public void Load()
        {
            if (SleepController.IsSleeping || ShopUI.IsOpen) return;
            if (!HasSave) { Toast("Chưa có file lưu"); return; }

            try
            {
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                if (data == null) { Toast("File lưu bị hỏng"); return; }

                var db = GameDatabase.Instance;
                if (db == null) { Debug.LogError("Thiếu vật thể GameDatabase trong màn chơi!"); return; }

                // Thời gian, tiền, thể lực
                TimeManager.Instance.LoadState(data.year, data.seasonIndex, data.day, data.hour, data.minute);
                MoneyManager.Instance.SetMoney(data.money);
                StaminaSystem.Instance.SetCurrent(data.stamina);
                if (WeatherManager.Instance != null) WeatherManager.Instance.SetWeather((WeatherType)data.weather);

                // Túi đồ
                var inv = InventoryManager.Instance;
                inv.ClearAll();
                foreach (var s in data.slots)
                {
                    var item = db.GetItem(s.itemName);
                    if (item == null) { Debug.LogWarning($"Không tìm thấy vật phẩm '{s.itemName}' trong GameDatabase."); continue; }
                    inv.SetSlot(s.index, item, s.count);
                }
                inv.NotifyChanged();
                inv.SelectSlot(data.selectedSlot);

                // Đất và cây
                var grid = GridManager.Instance;
                grid.ClearAllSoil();
                foreach (var s in data.soil)
                    grid.RestoreSoil(new Vector3Int(s.x, s.y, 0), (SoilState)s.state);

                var crops = CropManager.Instance;
                crops.ClearAllCrops();
                foreach (var c in data.crops)
                {
                    var crop = db.GetCrop(c.cropName);
                    if (crop == null) { Debug.LogWarning($"Không tìm thấy cây '{c.cropName}' trong GameDatabase."); continue; }
                    crops.RestoreCrop(new Vector3Int(c.x, c.y, 0), crop, c.stage, c.daysInStage, c.daysWithoutWater);
                }

                // Nhân vật
                var player = FindFirstObjectByType<PlayerMovement>();
                if (player != null)
                {
                    var pos = new Vector2(data.playerX, data.playerY);
                    player.transform.position = pos;
                    if (player.TryGetComponent<Rigidbody2D>(out var rb)) rb.position = pos;
                }

                Toast("Đã tải game");
            }
            catch (Exception e)
            {
                Debug.LogError("Tải game thất bại: " + e);
                Toast("Tải game thất bại!");
            }
        }

        // ---------- Thông báo nhỏ trên màn hình ----------
        private void Toast(string text)
        {
            message = text;
            messageUntil = Time.unscaledTime + 2f;
        }

        private void OnGUI()
        {
            if (Time.unscaledTime > messageUntil) return;
            var style = new GUIStyle(GUI.skin.label) { fontSize = 26, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(Screen.width / 2f - 250f, 60f, 500f, 40f), message, style);
        }
    }
}