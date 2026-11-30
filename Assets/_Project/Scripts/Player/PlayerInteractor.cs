using UnityEngine;
using Farm.Core;
using Farm.TimeSystem;
using Farm.Shop;
using Farm.Menus;
using Farm.Hud;
namespace Farm.Player
{
    /// <summary>Bấm E để tương tác với vật thể gần nhất trong tầm.</summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField, Min(0.5f)] private float interactRadius = 1.5f;

        private IInteractable current;

        private void Update()
        {
            if (SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen || InventoryUI.IsOpen || HelpUI.IsOpen) { current = null; return; }

            current = FindNearest();

            if (current != null && Input.GetKeyDown(KeyCode.E))
                current.Interact();
        }

        private IInteractable FindNearest()
        {
            IInteractable best = null;
            float bestDist = float.MaxValue;

            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, interactRadius))
            {
                if (!hit.TryGetComponent<IInteractable>(out var target)) continue;
                float d = Vector2.Distance(transform.position, hit.transform.position);
                if (d < bestDist) { bestDist = d; best = target; }
            }
            return best;
        }

        // Dòng gợi ý tạm bằng IMGUI, sau này thay bằng UI đẹp hơn.
        private void OnGUI()
        {
            if (current == null) return;
            var style = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height - 120f, 400f, 40f), current.Prompt, style);
        }
    }
}