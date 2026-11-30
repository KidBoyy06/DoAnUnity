using System;
using Farm.Data;

namespace Farm.Inventory
{
    /// <summary>Một ô túi đồ: loại vật phẩm + số lượng.</summary>
    [Serializable]
    public class ItemStack
    {
        public ItemData Item;
        public int Count;

        public ItemStack(ItemData item, int count)
        {
            Item = item;
            Count = count;
        }

        /// <summary>Còn chứa thêm được bao nhiêu nữa.</summary>
        public int FreeSpace => Item.MaxStackSize - Count;
    }
}