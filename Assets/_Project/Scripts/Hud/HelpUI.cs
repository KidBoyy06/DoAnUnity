using UnityEngine;
using Farm.Menus;
using Farm.Shop;
using Farm.TimeSystem;

namespace Farm.Hud
{
    /// <summary>Bảng hướng dẫn phím. F1 để mở/đóng. Tự hiện một lần ở lần chơi đầu tiên.</summary>
    public class HelpUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        public static int LastCloseFrame { get; private set; }

        private const string SeenKey = "help_seen";
        private GameObject root;

        private const string Guide =
            "DI CHUYỂN\n" +
            "  W A S D hoặc phím mũi tên\n\n" +
            "DÙNG ĐỒ ĐANG CẦM\n" +
            "  Phím 1-9 hoặc lăn chuột: chọn món trên thanh đồ nhanh\n" +
            "  Chuột trái: dùng món đang cầm lên ô gần nhân vật\n" +
            "  Cuốc: cuốc đất   Bình tưới: tưới   Liềm: thu hoạch\n" +
            "  Rìu: chặt cây   Cuốc chim: đập đá   Hạt giống: gieo\n\n" +
            "TƯƠNG TÁC\n" +
            "  E: ngủ (cạnh giường), mua bán (cạnh rương)\n" +
            "  I hoặc Tab: mở túi đồ\n" +
            "  Esc: tạm dừng / đóng bảng\n\n" +
            "LƯU GAME\n" +
            "  F5: lưu   F9: tải   (ngủ cũng tự lưu)\n" +
            "  O: bật/tắt âm thanh   H: mở bảng này\n\n" +
            "MẸO\n" +
            "  Cây cần tưới mỗi ngày, trừ khi trời mưa.\n" +
            "  Mỗi cây chỉ sống đúng mùa của nó.\n" +
            "  Hết thể lực thì đi ngủ hoặc ăn nông sản.";

        private void Awake()
        {
            IsOpen = false;
            MenuUtil.EnsureEventSystem();
            Build();
            root.SetActive(false);
        }

        private void Start()
        {
            // Lần chơi đầu tiên: tự mở một lần.
            if (PlayerPrefs.GetInt(SeenKey, 0) == 0) Open();
        }

        private void OnDestroy() => IsOpen = false;

        private void Update()
        {
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }
            if (!Input.GetKeyDown(KeyCode.H)) return;
            if (IsOpen) Close(); else Open();
        }

        private void Open()
        {
            if (IsOpen || SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen || InventoryUI.IsOpen) return;
            IsOpen = true;
            root.SetActive(true);
            TimeManager.Instance.SetPaused(true);
        }

        private void Close()
        {
            if (!IsOpen) return;
            LastCloseFrame = Time.frameCount;
            IsOpen = false;
            root.SetActive(false);
            PlayerPrefs.SetInt(SeenKey, 1);   // Đã xem rồi, lần sau không tự hiện
            PlayerPrefs.Save();
            if (!SleepController.IsSleeping) TimeManager.Instance.SetPaused(false);
        }

        private void Build()
        {
            var canvas = MenuUtil.MakeCanvas(transform, "HelpCanvas", 90);

            var rootRT = MenuUtil.NewUI("Root", canvas);
            MenuUtil.Stretch(rootRT);
            rootRT.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0.7f);
            root = rootRT.gameObject;

            var panel = MenuUtil.NewUI("Panel", rootRT);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(900f, 880f);
            panel.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.15f, 0.12f, 0.1f, 0.97f);

            MenuUtil.MakeLabel(panel, "HƯỚNG DẪN", 44, new Vector2(0f, 390f), new Vector2(600f, 60f),
                               new Color(1f, 0.9f, 0.4f));

            var body = MenuUtil.MakeLabel(panel, Guide, 26, new Vector2(0f, 20f), new Vector2(800f, 720f), Color.white);
            body.alignment = TextAnchor.UpperLeft;
            body.horizontalOverflow = HorizontalWrapMode.Wrap;

            MenuUtil.MakeButton(panel, "Đã hiểu (Esc)", new Vector2(0f, -390f), new Vector2(320f, 70f), Close);
        }
    }
}