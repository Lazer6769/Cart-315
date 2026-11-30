using UnityEngine;
using UnityEngine.UI;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Win_screen : MonoBehaviour
    {
        private GameObject _canvasObject;
        private GameObject _victoryOverlay;

        private void Awake()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("Could not load Unity's built-in UI font for the win screen.", this);
                enabled = false;
                return;
            }

            _canvasObject = new GameObject("Win Screen Canvas", typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = _canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            CanvasScaler scaler = _canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            _victoryOverlay = new GameObject(
                "Victory Overlay",
                typeof(RectTransform),
                typeof(Image));
            _victoryOverlay.transform.SetParent(canvas.transform, false);

            RectTransform overlayRect = _victoryOverlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;

            Image overlayImage = _victoryOverlay.GetComponent<Image>();
            overlayImage.color = new Color(0f, 0f, 0f, 0.75f);

            GameObject messageObject = new GameObject("Victory Message", typeof(RectTransform), typeof(Text));
            messageObject.transform.SetParent(_victoryOverlay.transform, false);

            RectTransform messageRect = messageObject.GetComponent<RectTransform>();
            messageRect.anchorMin = Vector2.zero;
            messageRect.anchorMax = Vector2.one;
            messageRect.offsetMin = new Vector2(40f, 40f);
            messageRect.offsetMax = new Vector2(-40f, -40f);

            Text message = messageObject.GetComponent<Text>();
            message.font = font;
            message.fontSize = 48;
            message.fontStyle = FontStyle.Bold;
            message.color = Color.white;
            message.alignment = TextAnchor.MiddleCenter;
            message.text = "YOU ESCAPED!\nAll 20 stains cleaned.";

            _victoryOverlay.SetActive(false);
        }

        private void OnEnable()
        {
            Stain_system.OnGameWon += ShowVictoryOverlay;
            if (Stain_system.CanEscape)
                ShowVictoryOverlay();
        }

        private void OnDisable()
        {
            Stain_system.OnGameWon -= ShowVictoryOverlay;
        }

        private void OnDestroy()
        {
            if (_victoryOverlay != null && _victoryOverlay.activeSelf)
                Time.timeScale = 1f;

            if (_canvasObject != null)
                Destroy(_canvasObject);
        }

        private void ShowVictoryOverlay()
        {
            if (_victoryOverlay == null || _victoryOverlay.activeSelf)
                return;

            _victoryOverlay.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
