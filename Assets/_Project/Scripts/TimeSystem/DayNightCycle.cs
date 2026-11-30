using UnityEngine;
using UnityEngine.Rendering.Universal;
using Farm.Core;

namespace Farm.TimeSystem
{
    /// <summary>Điều khiển Global Light 2D theo giờ trong ngày, có thêm màu xám xanh và tối hơn khi trời mưa.</summary>
    public class DayNightCycle : MonoBehaviour
    {
        [Header("Tham chiếu")]
        [SerializeField] private Light2D globalLight;

        [Header("Cấu hình (trục ngang 0..1 = 0:00 -> 24:00)")]
        [SerializeField] private Gradient lightColor;
        [SerializeField]
        private AnimationCurve lightIntensity =
            AnimationCurve.Linear(0f, 1f, 1f, 1f);

        [Header("Trời mưa")]
        [SerializeField] private Color rainTint = new(0.72f, 0.78f, 0.9f);
        [SerializeField, Range(0.2f, 1f)] private float rainIntensity = 0.7f;
        [Tooltip("Tốc độ chuyển từ nắng sang mưa (1 = mất 1 giây).")]
        [SerializeField, Min(0.1f)] private float rainBlendSpeed = 0.7f;

        private float rainBlend;
        private float rainTarget;

        private void Reset() => globalLight = GetComponent<Light2D>();

        private void OnEnable() => GameEvents.OnWeatherChanged += OnWeather;
        private void OnDisable() => GameEvents.OnWeatherChanged -= OnWeather;

        private void OnWeather(WeatherType type) =>
            rainTarget = type == WeatherType.Rainy ? 1f : 0f;

        private void Update()
        {
            if (TimeManager.Instance == null || globalLight == null) return;

            rainBlend = Mathf.MoveTowards(rainBlend, rainTarget, rainBlendSpeed * Time.unscaledDeltaTime);

            float t = TimeManager.Instance.TimeOfDay01;
            Color baseColor = lightColor.Evaluate(t);
            float baseIntensity = lightIntensity.Evaluate(t);

            globalLight.color = Color.Lerp(baseColor, baseColor * rainTint, rainBlend);
            globalLight.intensity = baseIntensity * Mathf.Lerp(1f, rainIntensity, rainBlend);
        }
    }
}