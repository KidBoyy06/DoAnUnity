using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Farm.Core;
using Farm.Save;
namespace Farm.TimeSystem
{
    /// <summary>
    /// Xử lý việc đi ngủ: tối dần -> qua ngày -> sáng dần.
    /// Lớp phủ đen tự dựng bằng code, không cần tạo Canvas.
    /// </summary>
    public class SleepController : MonoBehaviour
    {
        public static SleepController Instance { get; private set; }

        /// <summary>Script khác (di chuyển, công cụ) kiểm tra cờ này để tự khóa khi đang ngủ.</summary>
        public static bool IsSleeping { get; private set; }

        [SerializeField, Min(0.1f)] private float fadeDuration = 1f;
        [SerializeField, Min(0f)] private float holdDuration = 0.8f;

        private CanvasGroup fade;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            IsSleeping = false;
            BuildOverlay();
        }

        private void OnEnable() => GameEvents.OnTimeUp += Sleep;
        private void OnDisable() => GameEvents.OnTimeUp -= Sleep;

        private void OnDestroy()
        {
            if (Instance == this) { Instance = null; IsSleeping = false; }
        }

        public void Sleep()
        {
            if (IsSleeping) return;
            StartCoroutine(SleepRoutine());
        }

        private IEnumerator SleepRoutine()
        {
            IsSleeping = true;
            TimeManager.Instance.SetPaused(true);

            yield return Fade(1f);                               // Tối dần
            TimeManager.Instance.EndDay();                       // Qua ngày: cây lớn, đất khô, hồi thể lực
            yield return new WaitForSecondsRealtime(holdDuration);
            yield return Fade(0f);                               // Sáng dần
            if (SaveManager.Instance != null) SaveManager.Instance.Save();   // Tự lưu

            TimeManager.Instance.SetPaused(false);
            IsSleeping = false;                               // Sáng dần

            TimeManager.Instance.SetPaused(false);
            IsSleeping = false;
        }

        private IEnumerator Fade(float target)
        {
            float start = fade.alpha;
            float t = 0f;
            while (t < fadeDuration)
            {
                // unscaledDeltaTime: vẫn chạy đúng khi đang tua nhanh bằng phím M.
                t += Time.unscaledDeltaTime;
                fade.alpha = Mathf.Lerp(start, target, t / fadeDuration);
                yield return null;
            }
            fade.alpha = target;
        }

        private void BuildOverlay()
        {
            var canvasGO = new GameObject("SleepCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;   // Vẽ đè lên mọi thứ khác

            fade = canvasGO.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;
            fade.interactable = false;

            var img = new GameObject("Black", typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(canvasGO.transform, false);
            img.color = Color.black;
            img.raycastTarget = false;
            var rt = (RectTransform)img.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}