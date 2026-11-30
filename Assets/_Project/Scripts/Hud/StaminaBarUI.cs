using UnityEngine;
using UnityEngine.UI;
using Farm.Core;

namespace Farm.Hud
{
    public class StaminaBarUI : MonoBehaviour
    {
        [SerializeField] private Vector2 size = new(300f, 30f);

        private RectTransform fill;
        private Image fillImage;
        private Text label;

        private void Awake() => Build();

        private void OnEnable() => GameEvents.OnStaminaChanged += Refresh;
        private void OnDisable() => GameEvents.OnStaminaChanged -= Refresh;

        private void Build()
        {
            var canvasGO = new GameObject("StaminaCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Khung nền
            var bg = new GameObject("Background", typeof(RectTransform));
            bg.transform.SetParent(canvasGO.transform, false);
            var bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = bgRt.anchorMax = Vector2.zero;
            bgRt.pivot = Vector2.zero;
            bgRt.anchoredPosition = new Vector2(20f, 20f);
            bgRt.sizeDelta = size;
            bg.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

            // Phần thanh màu: co giãn bằng cách đổi neo bên phải
            var f = new GameObject("Fill", typeof(RectTransform));
            f.transform.SetParent(bg.transform, false);
            fill = (RectTransform)f.transform;
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = new Vector2(3f, 3f);
            fill.offsetMax = new Vector2(-3f, -3f);
            fillImage = f.AddComponent<Image>();

            // Chữ hiển thị số
            var t = new GameObject("Label", typeof(RectTransform));
            t.transform.SetParent(bg.transform, false);
            var trt = (RectTransform)t.transform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            label = t.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private void Refresh(float current, float max)
        {
            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            fill.anchorMax = new Vector2(ratio, 1f);
            fillImage.color = ratio > 0.5f ? new Color(0.3f, 0.8f, 0.3f)
                            : ratio > 0.25f ? new Color(0.95f, 0.8f, 0.2f)
                            : new Color(0.9f, 0.25f, 0.2f);
            label.text = $"Thể lực {Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
        }
    }
}