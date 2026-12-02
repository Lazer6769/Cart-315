using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Win_screen : MonoBehaviour
    {
        private const float ReturnToMenuDelaySeconds = 20f;

        [SerializeField] private AudioClip _winSound;

        private GameObject _canvasObject;
        private GameObject _victoryOverlay;
        private AudioSource _winAudioSource;

        private void Awake()
        {
            _winAudioSource = gameObject.AddComponent<AudioSource>();
            _winAudioSource.playOnAwake = false;
            _winAudioSource.spatialBlend = 0f;
            _winAudioSource.ignoreListenerPause = true;
            if (_winSound == null)
                Debug.LogError("Assign the sound to play when the player wins.", this);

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
            overlayImage.color = Color.black;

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
            if (_winSound != null)
                _winAudioSource.PlayOneShot(_winSound);
            Time.timeScale = 0f;
            StartCoroutine(ReturnToMainMenu());
        }

        private IEnumerator ReturnToMainMenu()
        {
            yield return new WaitForSecondsRealtime(ReturnToMenuDelaySeconds);

            Stain_system.ResetProgress();
            _victoryOverlay.SetActive(false);
            Time.timeScale = 1f;
            MainMenu.ShowMainMenu();

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
            {
                SceneManager.LoadScene(activeScene.buildIndex);
                yield break;
            }

#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(activeScene.path))
            {
                EditorSceneManager.LoadSceneInPlayMode(
                    activeScene.path,
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield break;
            }
#endif

            Debug.LogError($"Cannot reload the active scene '{activeScene.name}' because it is not in Build Settings.", this);
        }
    }
}
