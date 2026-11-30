using System;
using System.Collections.Generic;
using UnityEngine;
using Farm.Core;
using Farm.Data;

namespace Farm.Shop
{
    [Serializable]
    public class ShopEntry
    {
        public ItemData item;
        [Min(1)] public int price = 40;
    }

    /// <summary>Quầy hàng. Đứng gần bấm E để mở cửa hàng.</summary>
    public class ShopKeeper : MonoBehaviour, IInteractable
    {
        [Tooltip("Những món quầy này bán ra, kèm giá mua.")]
        [SerializeField] private List<ShopEntry> entries = new();

        public IReadOnlyList<ShopEntry> Entries => entries;
        public string Prompt => "Bấm E để mua bán";

        public void Interact()
        {
            if (ShopUI.Instance != null) ShopUI.Instance.Open(this);
        }
    }
}