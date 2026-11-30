using System.Collections.Generic;
using UnityEngine;
using Farm.Core;
using Farm.Data;
using Farm.Inventory;
using Farm.Tiles;

namespace Farm.Nodes
{
    /// <summary>
    /// Quản lý cây và đá. Mỗi node được nhận ra qua Tile ở lớp Obstacles:
    /// khớp Tile với ResourceNodeData trong danh sách thì ô đó là node phá được.
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance { get; private set; }

        [SerializeField] private List<ResourceNodeData> nodeTypes = new();

        // Số nhát đã đánh của từng ô (chỉ lưu ô đang bị đánh dở).
        private readonly Dictionary<Vector3Int, int> hits = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private ResourceNodeData Find(Vector3Int cell)
        {
            var tile = GridManager.Instance.GetObstacleTile(cell);
            if (tile == null) return null;
            foreach (var n in nodeTypes) if (n != null && n.Tile == tile) return n;
            return null;
        }

        /// <summary>Có node đúng công cụ ở ô này không (để biết có nên tốn thể lực).</summary>
        public bool CanHit(Vector3Int cell, ToolType tool)
        {
            var node = Find(cell);
            return node != null && node.RequiredTool == tool;
        }

        /// <summary>Đánh một nhát. Trả về true nếu có đánh trúng.</summary>
        public bool TryHit(Vector3Int cell, ToolType tool)
        {
            var node = Find(cell);
            if (node == null || node.RequiredTool != tool) return false;

            hits.TryGetValue(cell, out int count);
            count++;

            if (count < node.HitsToBreak)
            {
                hits[cell] = count;
                GameEvents.RaiseResourceHit(cell);   // <-- THÊM
                return true;
            }

            // Vỡ: xóa ô, cho vật phẩm.
            hits.Remove(cell);
            GridManager.Instance.SetObstacle(cell, null);

            int amount = node.RollDrop();
            int leftover = InventoryManager.Instance.AddItem(node.DropItem, amount);
            Debug.Log($"Nhận {amount - leftover} x {node.DropItem.DisplayName}" +
                      (leftover > 0 ? $" (túi đầy, mất {leftover})" : ""));

            GameEvents.RaiseResourceBroken(cell);
            return true;
        }
    }
}