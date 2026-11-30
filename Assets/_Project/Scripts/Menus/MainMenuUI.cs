using UnityEngine;
using UnityEngine.SceneManagement;
using Farm.Save;

namespace Farm.Menus
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private string gameScene = "SampleScene";

        private void Awake()
        {
            Time.timeScale = 1f;   // Phòng khi quay về từ màn chơi đang tua nhanh
            MenuUtil.EnsureEventSystem();
            Build();
        }

        private void Build()
        {
            var canvas = MenuUtil.MakeCanvas(transform, "MenuCanvas", 0);

            var bg = MenuUtil.NewUI("Background", canvas);
            MenuUtil.Stretch(bg);
            bg.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.12f, 0.25f, 0.16f);

            MenuUtil.MakeLabel(bg, "NÔNG TRẠI CỦA TÔI", 80, new Vector2(0f, 250f), new Vector2(1200f, 120f), new Color(1f, 0.9f, 0.4f));

            var size = new Vector2(420f, 80f);
            MenuUtil.MakeButton(bg, "Chơi mới", new Vector2(0f, 60f), size, () => StartGame(false));

            var cont = MenuUtil.MakeButton(bg, "Tiếp tục", new Vector2(0f, -40f), size, () => StartGame(true));
            cont.interactable = SaveManager.SaveExists;   // Chưa có file lưu thì nút xám

            MenuUtil.MakeButton(bg, "Thoát", new Vector2(0f, -140f), size, Quit);
        }

        private void StartGame(bool continueSave)
        {
            GameStartRequest.Continue = continueSave;
            SceneManager.LoadScene(gameScene);
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;   // Trong Editor thì dừng Play
#else
            Application.Quit();
#endif
        }
    }
}