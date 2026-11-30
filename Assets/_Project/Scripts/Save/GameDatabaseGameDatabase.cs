using System.Collections.Generic;
using UnityEngine;
using Farm.Data;

namespace Farm.Save
{
    /// <summary>
    /// Danh sách MỌI vật phẩm và cây trong game, kéo thả trong Inspector.
    /// Thêm asset mới vào game thì nhớ thêm vào đây, nếu không sẽ không tải lại được.
    /// </summary>
    public class GameDatabase : MonoBehaviour
    {
        public static GameDatabase Instance { get; private set; }

        [SerializeField] private List<ItemData> items = new();
        [SerializeField] private List<CropData> crops = new();

        private readonly Dictionary<string, ItemData> itemMap = new();
        private readonly Dictionary<string, CropData> cropMap = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            foreach (var i in items) if (i != null) itemMap[i.name] = i;
            foreach (var c in crops) if (c != null) cropMap[c.name] = c;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public ItemData GetItem(string assetName) =>
            assetName != null && itemMap.TryGetValue(assetName, out var i) ? i : null;

        public CropData GetCrop(string assetName) =>
            assetName != null && cropMap.TryGetValue(assetName, out var c) ? c : null;
    }
}