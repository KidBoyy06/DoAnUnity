using UnityEngine;
using UnityEngine.UI;
using Farm.Core;

namespace Farm.Climate
{
    /// <summary>Vẽ hạt mưa phủ màn hình và dòng chữ thời tiết. Chỉ lắng nghe sự kiện, không tự quyết định thời tiết.</summary>
    public class WeatherVisuals : MonoBehaviour
    {
        [SerializeField, Range(20, 400)] private int dropCount = 160;
        [SerializeField, Min(100f)] private float fallSpeed = 1400f;
        [SerializeField] private Color dropColor = new(0.7f, 0.8f, 1f, 0.45f);

        private const float W = 1920f, H = 1080f;

        private CanvasGroup rainGroup;
        private RectTransform[] drops;
        private float[] speeds;
        private Text label;
        private float targetAlpha;

        private void Awake() => Build();
        private void OnEnable() => GameEvents.OnWeatherChanged += OnWeather;
        private void OnDisable() => GameEvents.OnWeatherChanged -= OnWeather;

        private void OnWeather(WeatherType type)
        {
            bool rain = type == WeatherType.Rainy;
            targetAlpha = rain ? 1f : 0f;
            label.text = rain ? "Trời mưa" : "Trời nắng";
            label.color = rain ? new Color(0.65f, 0.8f, 1f) : new Color(1f, 0.9f, 0.5f);
        }

        private void Update()
        {
            // Dùng unscaledDeltaTime để mưa không rơi vọt lên khi tua nhanh bằng phím M.
            float dt = Time.unscaledDeltaTime;
            rainGroup.alpha = Mathf.MoveTowards(rainGroup.alpha, targetAlpha, 1.5f * dt);
            if (rainGroup.alpha <= 0f) return;

            for (int i = 0; i < drops.Length; i++)
            {
                Vector2 p = drops[i].anchoredPosition;
                p.y -= speeds[i] * dt;
                p.x -= speeds[i] * 0.14f * dt;    // Rơi hơi xiên

                if (p.y < -60f)
                {
                    p.y = H + Random.Range(0f, 100f);
                    p.x = Random.Range(0f, W + 200f);
                }
                drops[i].anchoredPosition = p;
            }
        }

        private void Build()
        {
            var canvasGO = new GameObject("WeatherCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -10;      // Thấp hơn Hotbar/tiền, nên mưa không che giao diện
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);

            // Vùng chứa hạt mưa
            var rain = new GameObject("Rain", typeof(RectTransform));
            rain.transform.SetParent(canvasGO.transform, false);
            var rainRT = (RectTransform)rain.transform;
            rainRT.anchorMin = Vector2.zero;
            rainRT.anchorMax = Vector2.one;
            rainRT.offsetMin = rainRT.offsetMax = Vector2.zero;
            rainGroup = rain.AddComponent<CanvasGroup>();
            rainGroup.alpha = 0f;
            rainGroup.blocksRaycasts = false;
            rainGroup.interactable = false;

            drops = new RectTransform[dropCount];
            speeds = new float[dropCount];
            for (int i = 0; i < dropCount; i++)
            {
                var d = new GameObject("Drop", typeof(RectTransform));
                d.transform.SetParent(rain.transform, false);
                var rt = (RectTransform)d.transform;
                rt.anchorMin = rt.anchorMax = Vector2.zero;   // Gốc ở góc dưới trái
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(3f, Random.Range(25f, 55f));
                rt.localRotation = Quaternion.Euler(0f, 0f, 8f);
                rt.anchoredPosition = new Vector2(Random.Range(0f, W + 200f), Random.Range(0f, H));

                var img = d.AddComponent<Image>();
                img.color = dropColor;
                img.raycastTarget = false;

                drops[i] = rt;
                speeds[i] = fallSpeed * Random.Range(0.8f, 1.2f);
            }

            // Chữ thời tiết, dưới số tiền ở góc trên phải
            var l = new GameObject("WeatherLabel", typeof(RectTransform));
            l.transform.SetParent(canvasGO.transform, false);
            var lrt = (RectTransform)l.transform;
            lrt.anchorMin = lrt.anchorMax = lrt.pivot = new Vector2(1f, 1f);
            lrt.anchoredPosition = new Vector2(-25f, -75f);
            lrt.sizeDelta = new Vector2(320f, 40f);
            label = l.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 26;
            label.alignment = TextAnchor.MiddleRight;
            label.raycastTarget = false;
        }
    }
}