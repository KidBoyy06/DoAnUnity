using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using Farm.Core;
using Farm.Data;
using Farm.Inventory;
using Farm.TimeSystem;
using Farm.Hud; 

namespace Farm.Shop
{
    /// <summary>
    /// Bảng cửa hàng tự dựng bằng code. Trái: mua. Phải: bán đồ trong túi.
    /// Khi mở thì dừng đồng hồ và khóa nhân vật (các script khác kiểm tra ShopUI.IsOpen).
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        public static ShopUI Instance { get; private set; }
        public static bool IsOpen { get; private set; }
        public static int LastCloseFrame { get; private set; }   // thêm cạnh IsOpen

        private GameObject root;
        private RectTransform buyList, sellList;
        private Text moneyText, statusText;
        private Font font;
        private ShopKeeper current;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            IsOpen = false;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureEventSystem();
            Build();
            root.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.OnInventoryChanged += Refresh;
            GameEvents.OnMoneyChanged += OnMoney;
        }

        private void OnDisable()
        {
            GameEvents.OnInventoryChanged -= Refresh;
            GameEvents.OnMoneyChanged -= OnMoney;
        }

        private void OnDestroy()
        {
            if (Instance == this) { Instance = null; IsOpen = false; }
        }

        private void Update()
        {
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
            if (InventoryUI.IsOpen || InventoryUI.LastCloseFrame == Time.frameCount) return;
        }

        private void OnMoney(int _) => Refresh();

        // ---------- Mở / đóng ----------
        public void Open(ShopKeeper keeper)
        {
            if (IsOpen || SleepController.IsSleeping) return;
            current = keeper;
            IsOpen = true;
            root.SetActive(true);
            TimeManager.Instance.SetPaused(true);
            Say("");
            Refresh();
        }

        public void Close()
        {
            if (!IsOpen) return;
            LastCloseFrame = Time.frameCount;   // <-- THÊM
            IsOpen = false;
            root.SetActive(false);
            if (!SleepController.IsSleeping) TimeManager.Instance.SetPaused(false);

        }

        // ---------- Mua / bán ----------
        private void Buy(ShopEntry e)
        {
            var money = MoneyManager.Instance;
            if (!money.TrySpend(e.price)) { Say("Không đủ tiền!"); return; }

            int leftover = InventoryManager.Instance.AddItem(e.item, 1);
            if (leftover > 0)
            {
                money.Add(e.price); // Túi đầy thì hoàn tiền
                Say("Túi đồ đã đầy!");
                return;
            }
            Say($"Đã mua {e.item.DisplayName}.");
        }

        private void Sell(int slotIndex, int amount)
        {
            var inv = InventoryManager.Instance;
            var stack = inv.GetSlot(slotIndex);
            if (stack == null) return;

            int n = Mathf.Min(amount, stack.Count);
            int unitPrice = stack.Item.SellPrice;
            string itemName = stack.Item.DisplayName;

            if (inv.RemoveAt(slotIndex, n))
            {
                MoneyManager.Instance.Add(unitPrice * n);
                Say($"Đã bán {n} x {itemName}, được {unitPrice * n}.");
            }
        }

        // ---------- Cập nhật danh sách ----------
        private void Refresh()
        {
            if (!IsOpen || current == null) return;

            Clear(buyList);
            Clear(sellList);
            moneyText.text = $"Tiền: {MoneyManager.Instance.Money}";

            foreach (var entry in current.Entries)
            {
                if (entry.item == null) continue;
                var e = entry; // bản sao để dùng trong lambda
                AddRow(buyList, $"{e.item.DisplayName} - {e.price}", "Mua", () => Buy(e));
            }

            var inv = InventoryManager.Instance;
            for (int i = 0; i < inv.TotalSlots; i++)
            {
                var s = inv.GetSlot(i);
                if (s == null || s.Item.Category == ItemCategory.Tool || s.Item.SellPrice <= 0) continue;
                int idx = i;
                AddRow(sellList, $"{s.Item.DisplayName} x{s.Count} ({s.Item.SellPrice}/cái)",
                       "Bán 1", () => Sell(idx, 1),
                       "Bán hết", () => Sell(idx, int.MaxValue));
            }
        }

        private void Say(string message) => statusText.text = message;

        private static void Clear(RectTransform list)
        {
            for (int i = list.childCount - 1; i >= 0; i--)
            {
                var child = list.GetChild(i);
                child.SetParent(null);       // Rút khỏi danh sách ngay để không bị đếm trùng
                Destroy(child.gameObject);
            }
        }

        // ---------- Dựng giao diện ----------
        private static void EnsureEventSystem()
        {
            // Giao diện có nút bấm cần EventSystem để nhận chuột.
            if (FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private void Build()
        {
            var canvasGO = new GameObject("ShopCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<GraphicRaycaster>();

            // Lớp mờ phủ toàn màn hình (cũng chặn chuột lọt xuống game)
            root = NewUI("Root", canvasGO.transform).gameObject;
            Stretch((RectTransform)root.transform);
            root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

            // Bảng chính ở giữa
            var panel = NewUI("Panel", root.transform);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(1100f, 700f);
            panel.gameObject.AddComponent<Image>().color = new Color(0.15f, 0.12f, 0.1f, 0.97f);

            MakeLabel(panel, "Title", "CỬA HÀNG", 36, TextAnchor.MiddleCenter,
                      new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -70f), new Vector2(0f, -10f));
            moneyText = MakeLabel(panel, "Money", "", 28, TextAnchor.MiddleLeft,
                      new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(30f, -70f), new Vector2(0f, -10f));
            moneyText.color = new Color(1f, 0.85f, 0.2f);

            MakeLabel(panel, "BuyHeader", "MUA", 28, TextAnchor.MiddleCenter,
                      new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(20f, -120f), new Vector2(-10f, -75f));
            MakeLabel(panel, "SellHeader", "BÁN (đồ trong túi)", 28, TextAnchor.MiddleCenter,
                      new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(10f, -120f), new Vector2(-20f, -75f));

            buyList = MakeScroll(panel, new Vector2(0f, 0f), new Vector2(0.5f, 1f),
                                 new Vector2(20f, 80f), new Vector2(-10f, -125f));
            sellList = MakeScroll(panel, new Vector2(0.5f, 0f), new Vector2(1f, 1f),
                                  new Vector2(10f, 80f), new Vector2(-20f, -125f));

            statusText = MakeLabel(panel, "Status", "", 24, TextAnchor.MiddleLeft,
                      new Vector2(0f, 0f), new Vector2(0.7f, 0f), new Vector2(30f, 15f), new Vector2(0f, 70f));

            // Nút đóng
            var close = MakeButton(panel, "Đóng (Esc)", 200f, Close);
            close.anchorMin = close.anchorMax = new Vector2(1f, 0f);
            close.pivot = new Vector2(1f, 0f);
            close.anchoredPosition = new Vector2(-25f, 15f);
            close.sizeDelta = new Vector2(200f, 55f);
        }

        private RectTransform NewUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private Text MakeLabel(RectTransform parent, string name, string text, int size, TextAnchor anchor,
                               Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
        {
            var rt = NewUI(name, parent);
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = offMin; rt.offsetMax = offMax;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = size; t.alignment = anchor;
            t.color = Color.white; t.text = text; t.raycastTarget = false;
            return t;
        }

        /// <summary>Tạo vùng danh sách có thanh cuộn (lăn chuột để cuộn). Trả về phần Content để thêm hàng vào.</summary>
        private RectTransform MakeScroll(RectTransform parent, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
        {
            var sv = NewUI("Scroll", parent);
            sv.anchorMin = aMin; sv.anchorMax = aMax;
            sv.offsetMin = offMin; sv.offsetMax = offMax;
            sv.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.25f);
            var scroll = sv.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.scrollSensitivity = 30f;

            var viewport = NewUI("Viewport", sv);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = NewUI("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = content.offsetMax = Vector2.zero;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.padding = new RectOffset(6, 6, 6, 6);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;
            return content;
        }

        private void AddRow(RectTransform list, string label, string b1, Action a1, string b2 = null, Action a2 = null)
        {
            var row = NewUI("Row", list);
            row.gameObject.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.08f);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 8f;
            h.padding = new RectOffset(10, 6, 4, 4);
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;

            var textRT = NewUI("Label", row);
            var t = textRT.gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = 22; t.alignment = TextAnchor.MiddleLeft;
            t.color = Color.white; t.text = label; t.raycastTarget = false;
            textRT.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            MakeButton(row, b1, 100f, a1);
            if (b2 != null) MakeButton(row, b2, 110f, a2);
        }

        private RectTransform MakeButton(RectTransform parent, string text, float width, Action onClick)
        {
            var rt = NewUI("Button", parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.25f, 0.55f, 0.3f);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick());
            rt.gameObject.AddComponent<LayoutElement>().preferredWidth = width;

            var label = NewUI("Text", rt);
            Stretch(label);
            var t = label.gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = 22; t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white; t.text = text; t.raycastTarget = false;
            return rt;
        }
    }
}