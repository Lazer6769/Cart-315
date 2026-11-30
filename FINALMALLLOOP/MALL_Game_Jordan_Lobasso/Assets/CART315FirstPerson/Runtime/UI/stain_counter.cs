using UnityEngine;
using UnityEngine.UI;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class stain_counter : MonoBehaviour
    {
        private Text _counterText;
        private GameObject _canvasObject;

        private void Awake()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("Could not load Unity's built-in UI font for the stain counter.", this);
                enabled = false;
                return;
            }

            _canvasObject = new GameObject("Stain Counter Canvas", typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = _canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = _canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject backgroundObject = new GameObject(
                "Stain Counter Background",
                typeof(RectTransform),
                typeof(Image));
            backgroundObject.transform.SetParent(canvas.transform, false);

            RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.one;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.pivot = Vector2.one;
            backgroundRect.anchoredPosition = new Vector2(-24f, -24f);
            backgroundRect.sizeDelta = new Vector2(360f, 64f);

            Image background = backgroundObject.GetComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.7f);

            GameObject textObject = new GameObject("Stain Counter Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(backgroundObject.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(16f, 8f);
            textRect.offsetMax = new Vector2(-16f, -8f);

            _counterText = textObject.GetComponent<Text>();
            _counterText.font = font;
            _counterText.fontSize = 26;
            _counterText.fontStyle = FontStyle.Bold;
            _counterText.color = Color.white;
            _counterText.alignment = TextAnchor.MiddleRight;
            _counterText.text = string.Empty;
        }

        private void OnEnable()
        {
            Stain_system.OnCleanedStainCountChanged += UpdateCounter;
            UpdateCounter(Stain_system.CleanedStainCount);
        }

        private void OnDisable()
        {
            Stain_system.OnCleanedStainCountChanged -= UpdateCounter;
        }

        private void OnDestroy()
        {
            if (_canvasObject != null)
                Destroy(_canvasObject);
        }

        private void UpdateCounter(int cleanedCount)
        {
            if (_counterText != null)
                _counterText.text = $"Stains cleaned: {cleanedCount}/{Stain_system.StainsRequiredToEscape}";
        }
    }
}
