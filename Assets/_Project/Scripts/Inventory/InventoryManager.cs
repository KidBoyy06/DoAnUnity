using System;
using System.Collections.Generic;
using UnityEngine;
using Farm.Core;
using Farm.Data;

namespace Farm.Inventory
{
    /// <summary>Vật phẩm cho sẵn lúc bắt đầu game (kéo thả trong Inspector).</summary>
    [Serializable]
    public class StartingItem
    {
        public ItemData item;
        [Min(1)] public int amount = 1;
    }

    /// <summary>
    /// Dữ liệu túi đồ. Ô null = ô trống. 9 ô đầu tiên chính là Hotbar.
    /// Không biết gì về giao diện: chỉ lưu dữ liệu và phát sự kiện khi thay đổi.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        public const int HotbarSize = 9;

        [SerializeField, Min(HotbarSize)] private int totalSlots = 27;
        [SerializeField] private List<StartingItem> startingItems = new();

        private ItemStack[] slots;

        public int SelectedIndex { get; private set; }
        public int TotalSlots => slots.Length;

        /// <summary>Vật phẩm đang cầm trên tay (có thể null).</summary>
        public ItemStack SelectedStack => slots[SelectedIndex];

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            slots = new ItemStack[totalSlots];
            foreach (var s in startingItems)
                if (s.item != null) AddItem(s.item, s.amount);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public ItemStack GetSlot(int index) => slots[index];

        // ---------- Thêm ----------
        /// <summary>
        /// Thêm vật phẩm. Ưu tiên gộp vào chồng sẵn có, rồi mới dùng ô trống.
        /// Trả về số lượng KHÔNG nhét vừa (0 = thêm hết).
        /// </summary>
        public int AddItem(ItemData item, int amount)
        {
            if (item == null || amount <= 0) return amount;

            // 1) Gộp vào các chồng cùng loại còn chỗ.
            for (int i = 0; i < slots.Length && amount > 0; i++)
            {
                var s = slots[i];
                if (s == null || s.Item != item || s.FreeSpace <= 0) continue;
                int add = Mathf.Min(amount, s.FreeSpace);
                s.Count += add;
                amount -= add;
            }

            // 2) Phần còn lại cho vào ô trống.
            for (int i = 0; i < slots.Length && amount > 0; i++)
            {
                if (slots[i] != null) continue;
                int add = Mathf.Min(amount, item.MaxStackSize);
                slots[i] = new ItemStack(item, add);
                amount -= add;
            }

            GameEvents.RaiseInventoryChanged();
            return amount;
        }

        // ---------- Bớt ----------
        public bool RemoveAt(int index, int amount = 1)
        {
            var s = slots[index];
            if (s == null || s.Count < amount) return false;

            s.Count -= amount;
            if (s.Count <= 0) slots[index] = null;

            GameEvents.RaiseInventoryChanged();
            return true;
        }

        // ---------- Đổi chỗ ----------
        public void Swap(int a, int b)
        {
            if (a == b) return;
            (slots[a], slots[b]) = (slots[b], slots[a]);
            GameEvents.RaiseInventoryChanged();
        }
        /// <summary>Chuyển món từ ô này sang ô khác: cùng loại thì gộp chồng, khác loại thì đổi chỗ.</summary>
        public void MoveOrMerge(int from, int to)
        {
            if (from == to) return;
            var a = slots[from];
            var b = slots[to];
            if (a == null) return;

            if (b != null && b.Item == a.Item && a.Item.IsStackable)
            {
                int add = Mathf.Min(a.Count, b.FreeSpace);
                b.Count += add;
                a.Count -= add;
                if (a.Count <= 0) slots[from] = null;
                GameEvents.RaiseInventoryChanged();
            }
            else Swap(from, to);
        }

        // ---------- Chọn ô trên Hotbar ----------
        public void SelectSlot(int index)
        {
            index = Mathf.Clamp(index, 0, HotbarSize - 1);
            if (index == SelectedIndex) return;
            SelectedIndex = index;
            GameEvents.RaiseSelectedSlotChanged(index);
        }
        public void ClearAll()
        {
            for (int i = 0; i < slots.Length; i++) slots[i] = null;
        }

        /// <summary>Đặt thẳng một ô (dùng khi tải game). Gọi NotifyChanged() một lần sau khi đặt xong.</summary>
        public void SetSlot(int index, ItemData item, int count)
        {
            if (index < 0 || index >= slots.Length || item == null || count <= 0) return;
            slots[index] = new ItemStack(item, Mathf.Min(count, item.MaxStackSize));
        }

        public void NotifyChanged() => GameEvents.RaiseInventoryChanged();
    }
}