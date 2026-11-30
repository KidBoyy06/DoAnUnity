using UnityEngine;
using Farm.Crops;
using Farm.Data;
using Farm.Inventory;

namespace Farm.Tiles
{
    /// <summary>
    /// Thử tạm: chuột trái = cuốc, chuột phải = tưới,
    /// P = gieo hạt đang cầm, H = thu hoạch, G = cho cây chín ngay.
    /// Xóa khi có Tool System.
    /// </summary>
    public class GridTester : MonoBehaviour
    {
        private void Update()
        {
            var gm = GridManager.Instance;
            var cm = CropManager.Instance;
            var inv = InventoryManager.Instance;
            if (gm == null || cm == null || inv == null || Camera.main == null) return;

            Vector3Int cell = gm.GetMouseCell(Camera.main);

            if (Input.GetMouseButtonDown(0)) gm.TryTill(cell);
            if (Input.GetMouseButtonDown(1)) gm.TryWater(cell);
            if (Input.GetKeyDown(KeyCode.H)) cm.TryHarvest(cell);
            if (Input.GetKeyDown(KeyCode.G)) cm.DebugRipen(cell);

            if (Input.GetKeyDown(KeyCode.P))
            {
                // Chỉ gieo được khi đang cầm hạt giống.
                var seed = inv.SelectedStack?.Item as SeedData;
                if (seed == null) { Debug.Log("Đang không cầm hạt giống."); return; }

                // Gieo thành công mới trừ 1 hạt.
                if (cm.TryPlant(cell, seed)) inv.RemoveAt(inv.SelectedIndex, 1);
            }
        }
    }
}