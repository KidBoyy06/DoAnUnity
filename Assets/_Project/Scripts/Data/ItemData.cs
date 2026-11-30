using System;
using UnityEngine;

namespace Farm.Data
{
    public enum ItemCategory { Tool, Seed, Produce, Resource, Misc }

    /// <summary>Lớp cha của mọi vật phẩm. Không tạo asset trực tiếp từ lớp này.</summary>
    public abstract class ItemData : ScriptableObject
    {
        [Header("Định danh")]
        [SerializeField, HideInInspector] private string id;
        [SerializeField] private string displayName;
        [SerializeField, TextArea(2, 4)] private string description;

        [Header("Hiển thị")]
        [SerializeField] private Sprite icon;

        [Header("Túi đồ")]
        [SerializeField, Min(1)] private int maxStackSize = 99;

        [Header("Kinh tế")]
        [SerializeField, Min(0)] private int sellPrice;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public int MaxStackSize => maxStackSize;
        public int SellPrice => sellPrice;
        public bool IsStackable => maxStackSize > 1;

        public abstract ItemCategory Category { get; }

#if UNITY_EDITOR
        // Tự sinh mã ID duy nhất khi asset được tạo.
        protected virtual void OnValidate()
        {
            if (string.IsNullOrEmpty(id))
                id = Guid.NewGuid().ToString();
        }
#endif
    }
}