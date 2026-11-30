using UnityEngine;
using UnityEngine.UI;
using Farm.Core;
using Farm.Inventory;
using Farm.Menus;
using Farm.Shop;
using Farm.TimeSystem;

namespace Farm.Hud
{
    /// <summary>Túi đồ lớn. I / Tab để mở. Bấm 1 ô để nhấc, bấm ô khác để đổi chỗ hoặc gộp.</summary>
    public class InventoryUI : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        public static int LastCloseFrame { get; private set; }

        [SerializeField] private float slotSize = 84f;
        [SerializeField] private float spacing = 8f;

        private const int Columns = 9;

        private GameObject root;
        private Image[] backgrounds;
        private Image[] icons;
        private Text[] labels;
        private Text[] counts;
        private Text infoText;
        private int picked = -1;   // Ô đang nhấc
        private int focus = -1;    // Ô vừa bấm (để hiện thông tin)

        private void Awake()
        {
            IsOpen = false;
            MenuUtil.EnsureEventSystem();
            Build();
            root.SetActive(false);
        }

        private void OnEnable() => GameEvents.OnInventoryChanged += Refresh;
        private void OnDisable() => GameEvents.OnInventoryChanged -= Refresh;
        private void OnDestroy() => IsOpen = false;

        private void Update()
        {
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }

            if (Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Tab))
            {
                if (IsOpen) Close(); else Open();
            }
        }

        private void Open()
        {
            // Không mở khi đang ngủ, mở cửa hàng hay tạm dừng.
            if (SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen) return;
            IsOpen = true;
            picked = focus = -1;
            root.SetActive(true);
            TimeManager.Instance.SetPaused(true);
            Refresh();
        }

        private void Close()
        {
            if (!IsOpen) return;
            LastCloseFrame = Time.frameCount;
            IsOpen = false;
            root.SetActive(false);
            if (!SleepController.IsSleeping) TimeManager.Instance.SetPaused(false);
        }

        // ---------- Bấm vào ô ----------
        private void OnSlotClicked(int i)
        {
            var inv = InventoryManager.Instance;
            focus = i;

            if (picked < 0)
            {
                if (inv.GetSlot(i) != null) picked = i;   // Nhấc món lên
            }
            else if (picked == i)
            {
                picked = -1;                                // Bấm lại để bỏ chọn
            }
            else
            {
                inv.MoveOrMerge(picked, i);                 // Đổi chỗ hoặc gộp (tự phát sự kiện)
                picked = -1;
            }
            Refresh();
        }

        // ---------- Cập nhật hiển thị ----------
        private void Refresh()
        {
            if (!IsOpen || backgrounds == null) return;
            var inv = InventoryManager.Instance;

            for (int i = 0; i < backgrounds.Length; i++)
            {
                bool isHotbar = i < InventoryManager.HotbarSize;
                backgrounds[i].color =
                    i == picked ? new Color(1f, 0.85f, 0.2f, 0.95f) :
                    isHotbar ? new Color(0.35f, 0.28f, 0.2f, 0.95f) :
                               new Color(0.22f, 0.2f, 0.18f, 0.95f);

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
                labels[i].text = hasIcon ? "" : stack.Item.DisplayName;
                counts[i].text = stack.Count > 1 ? stack.Count.ToString() : "";
            }

            // Dòng thông tin
            var f = focus >= 0 ? inv.GetSlot(focus) : null;
            if (f == null)
                infoText.text = picked >= 0 ? "Bấm vào ô khác để đổi chỗ" : "Bấm vào một món để nhấc nó lên";
            else
                infoText.text = $"{f.Item.DisplayName} x{f.Count}   (giá bán {f.Item.SellPrice}/cái)\n{f.Item.Description}";
        }

        // ---------- Dựng giao diện ----------
        private void Build()
        {
            int total = InventoryManager.Instance != null ? InventoryManager.Instance.TotalSlots : 27;
            // InventoryManager có thể chưa Awake xong, nên lấy số ô lúc mở nếu cần: mặc định 27.
            total = Mathf.Max(total, InventoryManager.HotbarSize);
            int rows = Mathf.CeilToInt(total / (float)Columns);

            var canvas = MenuUtil.MakeCanvas(transform, "InventoryCanvas", 60);

            var rootRT = MenuUtil.NewUI("Root", canvas);
            MenuUtil.Stretch(rootRT);
            rootRT.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            root = rootRT.gameObject;

            float gridW = Columns * slotSize + (Columns - 1) * spacing;
            float gridH = rows * slotSize + (rows - 1) * spacing;

            var panel = MenuUtil.NewUI("Panel", rootRT);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(gridW + 80f, gridH + 300f);
            panel.gameObject.AddComponent<Image>().color = new Color(0.15f, 0.12f, 0.1f, 0.97f);

            MenuUtil.MakeLabel(panel, "TÚI ĐỒ", 40, new Vector2(0f, panel.sizeDelta.y / 2f - 45f),
                               new Vector2(400f, 60f), Color.white);
            MenuUtil.MakeLabel(panel, "Hàng trên cùng là thanh đồ nhanh (phím 1-9)", 20,
                               new Vector2(0f, panel.sizeDelta.y / 2f - 85f), new Vector2(700f, 30f),
                               new Color(1f, 1f, 1f, 0.6f));

            backgrounds = new Image[total];
            icons = new Image[total];
            labels = new Text[total];
            counts = new Text[total];

            float startX = -gridW / 2f;
            float startY = gridH / 2f + 20f;

            for (int i = 0; i < total; i++)
            {
                int col = i % Columns, row = i / Columns;
                var slot = MenuUtil.NewUI($"Slot{i}", panel);
                slot.anchorMin = slot.anchorMax = new Vector2(0.5f, 0.5f);
                slot.pivot = new Vector2(0f, 1f);
                slot.sizeDelta = new Vector2(slotSize, slotSize);
                slot.anchoredPosition = new Vector2(startX + col * (slotSize + spacing),
                                                    startY - row * (slotSize + spacing));

                backgrounds[i] = slot.gameObject.AddComponent<Image>();
                var btn = slot.gameObject.AddComponent<Button>();
                btn.targetGraphic = backgrounds[i];
                int index = i;                                  // Bản sao cho lambda
                btn.onClick.AddListener(() => OnSlotClicked(index));

                icons[i] = MakeChild<Image>(slot, "Icon", 8f);
                icons[i].preserveAspect = true;
                icons[i].raycastTarget = false;
                labels[i] = MakeText(slot, "Label", 15, TextAnchor.MiddleCenter);
                counts[i] = MakeText(slot, "Count", 18, TextAnchor.LowerRight);
            }

            // Dòng thông tin ở dưới
            var info = MenuUtil.NewUI("Info", panel);
            info.anchorMin = new Vector2(0f, 0f); info.anchorMax = new Vector2(1f, 0f);
            info.pivot = new Vector2(0.5f, 0f);
            info.offsetMin = new Vector2(40f, 90f); info.offsetMax = new Vector2(-40f, 190f);
            infoText = info.gameObject.AddComponent<Text>();
            infoText.font = MenuUtil.Font; infoText.fontSize = 24;
            infoText.alignment = TextAnchor.UpperLeft; infoText.color = Color.white;
            infoText.raycastTarget = false;

            MenuUtil.MakeButton(panel, "Đóng (I)", new Vector2(0f, -panel.sizeDelta.y / 2f + 45f),
                                new Vector2(220f, 60f), Close);
        }

        private static T MakeChild<T>(RectTransform parent, string name, float pad) where T : Component
        {
            var rt = MenuUtil.NewUI(name, parent);
            MenuUtil.Stretch(rt);
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
            return rt.gameObject.AddComponent<T>();
        }

        private static Text MakeText(RectTransform parent, string name, int size, TextAnchor anchor)
        {
            var t = MakeChild<Text>(parent, name, 4f);
            t.font = MenuUtil.Font; t.fontSize = size; t.alignment = anchor;
            t.color = Color.white; t.raycastTarget = false;
            return t;
        }
    }
}