using UnityEngine;
using UnityEngine.UI;
using Farm.Core;

namespace Farm.Hud
{
    public class MoneyUI : MonoBehaviour
    {
        private Text label;

        private void Awake() => Build();
        private void OnEnable() => GameEvents.OnMoneyChanged += Refresh;
        private void OnDisable() => GameEvents.OnMoneyChanged -= Refresh;

        private void Build()
        {
            var canvasGO = new GameObject("MoneyCanvas");
            canvasGO.transform.SetParent(transform, false);
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(canvasGO.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-25f, -20f);
            rt.sizeDelta = new Vector2(320f, 50f);

            label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleRight;
            label.color = new Color(1f, 0.85f, 0.2f);
            label.raycastTarget = false;
        }

        private void Refresh(int money) => label.text = $"Tiền: {money}";
    }
}