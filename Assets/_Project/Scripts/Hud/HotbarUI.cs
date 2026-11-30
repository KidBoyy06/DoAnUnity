using UnityEngine;
using UnityEngine.UI;
using Farm.Core;
using Farm.Inventory;

namespace Farm.Hud
{
    /// <summary>
    /// Vẽ Hotbar ở giữa dưới màn hình và nhận phím 1-9 / lăn chuột.
    /// Chỉ ĐỌC dữ liệu từ InventoryManager, không tự sửa dữ liệu (trừ việc chọn ô).
    /// </summary>
    public class HotbarUI : MonoBehaviour
    {
        [SerializeField] private float slotSize = 80f;
        [SerializeField] private float spacing = 8f;
        [SerializeField] private Color normalColor = new(0f, 0f, 0f, 0.55f);
        [SerializeField] private Color selectedColor = new(1f, 0.85f, 0.2f, 0.9f);

        private const int Count = InventoryManager.HotbarSize;

        private Image[] backgrounds;
        private Image[] icons;
        private Text[] labels;
        private Text[] counts;
        private Font font;

        private void Awake() => Build();

        private void OnEnable()
        {
            GameEvents.OnInventoryChanged += Refresh;
            GameEvents.OnSelectedSlotChanged += OnSelectionChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnInventoryChanged -= Refresh;
            GameEvents.OnSelectedSlotChanged -= OnSelectionChanged;
        }

        private void Start() => Refresh();

        private void Update()
        {
            var inv = InventoryManager.Instance;
            if (inv == null) return;

            // Phím 1..9
            for (int i = 0; i < Count; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) inv.SelectSlot(i);

            // Lăn chuột
            float scroll = Input.mouseScrollDelta.y;
            if (scroll > 0f) inv.SelectSlot((inv.SelectedIndex - 1 + Count) % Count);
            else if (scroll < 0f) inv.SelectSlot((inv.SelectedIndex + 1) % Count);
        }

        private void OnSelectionChanged(int _) => Refresh();

        // ---------- Dựng giao diện ----------
        private void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Canvas riêng
            var canvasGO = new GameObject("HotbarCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Khung chứa các ô, neo ở giữa đáy màn hình
            var panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(canvasGO.transform, false);
            var prt = (RectTransform)panel.transform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0f);
            prt.pivot = new Vector2(0.5f, 0f);
            prt.anchoredPosition = new Vector2(0f, 20f);
            prt.sizeDelta = new Vector2(Count * slotSize + (Count - 1) * spacing, slotSize);

            backgrounds = new Image[Count];
            icons = new Image[Count];
            labels = new Text[Count];
            counts = new Text[Count];

            for (int i = 0; i < Count; i++)
            {
                var slot = new GameObject($"Slot{i + 1}", typeof(RectTransform));
                slot.transform.SetParent(panel.transform, false);
                var srt = (RectTransform)slot.transform;
                srt.anchorMin = srt.anchorMax = new Vector2(0f, 0.5f);
                srt.pivot = new Vector2(0f, 0.5f);
                srt.sizeDelta = new Vector2(slotSize, slotSize);
                srt.anchoredPosition = new Vector2(i * (slotSize + spacing), 0f);

                backgrounds[i] = slot.AddComponent<Image>();

                icons[i] = MakeChildImage(slot.transform, "Icon", 8f);
                labels[i] = MakeText(slot.transform, "Label", 14, TextAnchor.MiddleCenter, 4f);
                counts[i] = MakeText(slot.transform, "Count", 16, TextAnchor.LowerRight, 4f);
                MakeText(slot.transform, "Key", 12, TextAnchor.UpperLeft, 4f).text = (i + 1).ToString();
            }
        }

        private Image MakeChildImage(Transform parent, string name, float padding)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
            var img = go.AddComponent<Image>();
            img.preserveAspect = true;
            return img;
        }

        private Text MakeText(Transform parent, string name, int size, TextAnchor anchor, float padding)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = Color.white;
            t.raycastTarget = false;
            return t;
        }

        // ---------- Cập nhật hiển thị ----------
        private void Refresh()
        {
            var inv = InventoryManager.Instance;
            if (inv == null || backgrounds == null) return;

            for (int i = 0; i < Count; i++)
            {
                backgrounds[i].color = i == inv.SelectedIndex ? selectedColor : normalColor;

                var stack = inv.GetSlot(i);
                if (stack == null)
                {
                    icons[i].enabled = false;
                    labels[i].text = "";
                    counts[i].text = "";
                    continue;
                }

                bool hasIcon = stack.Item.Icon != null;
                icons[i].enabled = hasIcon;
                icons[i].sprite = stack.Item.Icon;
                // Chưa có icon thì hiện tên vật phẩm thay thế.
                labels[i].text = hasIcon ? "" : stack.Item.DisplayName;
                counts[i].text = stack.Count > 1 ? stack.Count.ToString() : "";
            }
        }
    }
}