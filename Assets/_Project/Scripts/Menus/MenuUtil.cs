using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Farm.Menus
{
    public static class MenuUtil
    {
        public static Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        public static RectTransform NewUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static Transform MakeCanvas(Transform parent, string name, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            go.AddComponent<GraphicRaycaster>();
            return go.transform;
        }

        public static Text MakeLabel(RectTransform parent, string text, int size, Vector2 pos, Vector2 dim, Color color)
        {
            var rt = NewUI("Label", parent);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = dim;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font; t.fontSize = size; t.alignment = TextAnchor.MiddleCenter;
            t.color = color; t.text = text; t.raycastTarget = false;
            return t;
        }

        public static Button MakeButton(RectTransform parent, string text, Vector2 pos, Vector2 dim, UnityAction onClick)
        {
            var rt = NewUI("Button_" + text, parent);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = dim;
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.25f, 0.55f, 0.3f);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            var label = NewUI("Text", rt);
            Stretch(label);
            var t = label.gameObject.AddComponent<Text>();
            t.font = Font; t.fontSize = 30; t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white; t.text = text; t.raycastTarget = false;
            return btn;
        }
    }
}