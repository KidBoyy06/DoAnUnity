using UnityEngine;
using UnityEngine.SceneManagement;
using Farm.Save;
using Farm.Shop;
using Farm.TimeSystem;
using Farm.Hud;

namespace Farm.Menus
{
    /// <summary>Esc để mở/đóng. Khi mở: dừng đồng hồ và khóa nhân vật (script khác kiểm tra PauseMenu.IsOpen).</summary>
    public class PauseMenu : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }

        [SerializeField] private string mainMenuScene = "MainMenu";

        private GameObject root;

        private void Awake()
        {
            IsOpen = false;
            MenuUtil.EnsureEventSystem();
            Build();
            root.SetActive(false);
        }

        private void OnDestroy() => IsOpen = false;

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;

            // Esc dùng để đóng cửa hàng thì không mở menu tạm dừng cùng lúc.
            if (ShopUI.IsOpen || ShopUI.LastCloseFrame == Time.frameCount) return;
            if (SleepController.IsSleeping) return;
            if (InventoryUI.IsOpen || InventoryUI.LastCloseFrame == Time.frameCount) return;
            if (HelpUI.IsOpen || HelpUI.LastCloseFrame == Time.frameCount) return;

            if (IsOpen) Close(); else Open();
        }

        private void Open()
        {
            IsOpen = true;
            root.SetActive(true);
            TimeManager.Instance.SetPaused(true);
        }

        private void Close()
        {
            IsOpen = false;
            root.SetActive(false);
            TimeManager.Instance.SetPaused(false);
        }

        private void Build()
        {
            var canvas = MenuUtil.MakeCanvas(transform, "PauseCanvas", 80);

            var rootRT = MenuUtil.NewUI("Root", canvas);
            MenuUtil.Stretch(rootRT);
            rootRT.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0.65f);
            root = rootRT.gameObject;

            var panel = MenuUtil.NewUI("Panel", rootRT);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(500f, 520f);
            panel.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.15f, 0.12f, 0.1f, 0.97f);

            MenuUtil.MakeLabel(panel, "TẠM DỪNG", 44, new Vector2(0f, 200f), new Vector2(400f, 60f), Color.white);
            var size = new Vector2(340f, 70f);
            MenuUtil.MakeButton(panel, "Tiếp tục", new Vector2(0f, 90f), size, Close);
            MenuUtil.MakeButton(panel, "Lưu game", new Vector2(0f, 0f), size, () =>
            {
                if (SaveManager.Instance != null) SaveManager.Instance.Save();
            });
            MenuUtil.MakeButton(panel, "Về menu chính", new Vector2(0f, -90f), size, () =>
                SceneManager.LoadScene(mainMenuScene));
            MenuUtil.MakeLabel(panel, "Chưa lưu thì tiến độ sẽ mất", 22, new Vector2(0f, -190f),
                               new Vector2(440f, 40f), new Color(1f, 1f, 1f, 0.6f));
        }
    }
}