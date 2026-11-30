using UnityEngine;
using Farm.TimeSystem;
using Farm.Shop;
using Farm.Menus;
using Farm.Hud;
namespace Farm.Player
{
    /// <summary>Di chuyển nhân vật 4 hướng bằng WASD / phím mũi tên.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 4f;

        private Rigidbody2D rb;
        private Vector2 input;

        private void Awake() => rb = GetComponent<Rigidbody2D>();

        private void Update()
        {
            if (SleepController.IsSleeping || ShopUI.IsOpen || PauseMenu.IsOpen || InventoryUI.IsOpen || HelpUI.IsOpen) { input = Vector2.zero; return; }

            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = input.normalized;
            if (input != Vector2.zero) Facing = input;
        }

        // Di chuyển vật lý đặt trong FixedUpdate để va chạm với hàng rào chính xác.
        private void FixedUpdate() => rb.MovePosition(rb.position + input * (moveSpeed * Time.fixedDeltaTime));
        public Vector2 Facing { get; private set; } = Vector2.down;
        public bool IsMoving => input.sqrMagnitude > 0.01f;
    }
}