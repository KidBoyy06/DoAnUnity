using UnityEngine;
using Farm.Crops;
using Farm.Data;
using Farm.Inventory;
using Farm.Tiles;
using Farm.TimeSystem;
using Farm.Nodes;
using Farm.Shop;
using Farm.Menus;
using Farm.Hud;
namespace Farm.Player
{
    /// <summary>
    /// Gắn lên nhân vật. Chuột trái dùng món đang cầm lên ô dưới con trỏ,
    /// nhưng chỉ khi ô đó nằm trong tầm với của nhân vật.
    /// </summary>
    public class PlayerToolController : MonoBehaviour
    {
        [Tooltip("Tầm với tính bằng đơn vị thế giới (1 ô = 1 đơn vị).")]
        [SerializeField, Min(0.5f)] private float reachDistance = 2f;

        private float nextUseTime;

        private void Update()
        {
            var gm = GridManager.Instance;
            var cm = CropManager.Instance;
            var inv = InventoryManager.Instance;
            if (gm == null || cm == null || inv == null || Camera.main == null) return;
            if (SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen || InventoryUI.IsOpen || HelpUI.IsOpen) return;
            Vector3Int cell = gm.GetMouseCell(Camera.main);
            bool inReach = IsInReach(gm, cell);

            // Chỉ hiện con trỏ khi ô trong tầm với.
            if (inReach) gm.ShowCursor(cell); else gm.HideCursor();

            // Phím thử: cho cây dưới con trỏ chín ngay.
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (Input.GetKeyDown(KeyCode.G) && inReach) cm.DebugRipen(cell);
            #endif

            if (!Input.GetMouseButtonDown(0)) return;
            if (!inReach) { Debug.Log("Ô này quá xa, hãy lại gần hơn."); return; }

            var stack = inv.SelectedStack;
            if (stack == null) return;

            switch (stack.Item)
            {
                case ToolData tool:
                    UseTool(tool, cell);
                    break;

                case SeedData seed:
                    if (cm.TryPlant(cell, seed)) inv.RemoveAt(inv.SelectedIndex, 1);
                    break;

                case ProduceData food when food.IsEdible:
                    StaminaSystem.Instance.Restore(food.StaminaRestore);
                    inv.RemoveAt(inv.SelectedIndex, 1);
                    break;
            }
        }

        private bool IsInReach(GridManager gm, Vector3Int cell)
        {
            Vector3 center = gm.CellToWorldCenter(cell);
            return Vector2.Distance(transform.position, center) <= reachDistance;
        }

        private void UseTool(ToolData tool, Vector3Int cell)
        {
            var stamina = StaminaSystem.Instance;
            if (stamina == null || Time.unscaledTime < nextUseTime) return;

            if (!stamina.HasEnough(tool.StaminaCost))
            {
                Debug.Log("Hết thể lực! Hãy ngủ (bấm N) hoặc ăn gì đó.");
                return;
            }

            bool success = tool.ToolType switch
            {
                ToolType.Hoe => GridManager.Instance.TryTill(cell),
                ToolType.WateringCan => GridManager.Instance.TryWater(cell),
                ToolType.Sickle => CropManager.Instance.TryHarvest(cell),
                ToolType.Axe => ResourceManager.Instance.TryHit(cell, ToolType.Axe),
                ToolType.Pickaxe => ResourceManager.Instance.TryHit(cell, ToolType.Pickaxe),
                _ => false
            };

            if (!success) return; // Thất bại thì không tốn thể lực.

            stamina.TryConsume(tool.StaminaCost);
            nextUseTime = Time.unscaledTime + tool.UseCooldown;
        }

       
    }
}