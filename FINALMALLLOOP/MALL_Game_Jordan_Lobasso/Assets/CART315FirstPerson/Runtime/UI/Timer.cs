using UnityEngine;
using UnityEngine.UI;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Timer : MonoBehaviour
    {
        private const float SecondsPerInGameHour = 60f;
        private const int GameHoursUntilReset = 6;

        [SerializeField] private AudioClip _failedResetSound;
        [SerializeField] private AudioClip _respawnSound;

        private Text _clockText;
        private GameObject _canvasObject;
        private FPController _player;
        private Vector3 _startingPosition;
        private Quaternion _startingRotation;
        private float _elapsedSeconds;
        private bool _stoppedAtSixAm;

        private void Awake()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("Could not load Unity's built-in UI font for the in-game timer.", this);
                enabled = false;
                return;
            }

            _canvasObject = new GameObject("In-Game Clock Canvas", typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = _canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 150;

            CanvasScaler scaler = _canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject backgroundObject = new GameObject(
                "In-Game Clock Background",
                typeof(RectTransform),
                typeof(Image));
            backgroundObject.transform.SetParent(canvas.transform, false);

            RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
            backgroundRect.anchorMin = new Vector2(0.5f, 1f);
            backgroundRect.anchorMax = new Vector2(0.5f, 1f);
            backgroundRect.pivot = new Vector2(0.5f, 1f);
            backgroundRect.anchoredPosition = new Vector2(0f, -24f);
            backgroundRect.sizeDelta = new Vector2(240f, 58f);

            Image background = backgroundObject.GetComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.7f);

            GameObject textObject = new GameObject("In-Game Clock Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(backgroundObject.transform, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8f, 4f);
            textRect.offsetMax = new Vector2(-8f, -4f);

            _clockText = textObject.GetComponent<Text>();
            _clockText.font = font;
            _clockText.fontSize = 30;
            _clockText.fontStyle = FontStyle.Bold;
            _clockText.color = Color.white;
            _clockText.alignment = TextAnchor.MiddleCenter;
            UpdateClockText();
        }

        private void Start()
        {
            _player = FindFirstObjectByType<FPController>();
            if (_player == null)
            {
                Debug.LogError("Could not find the player to reset at 6:00 AM.", this);
                enabled = false;
                return;
            }

            _startingPosition = _player.transform.position;
            _startingRotation = _player.transform.rotation;
            if (_failedResetSound == null)
                Debug.LogError("Assign the sound to play when the player resets at 6:00 AM.", this);
            if (_respawnSound == null)
                Debug.LogError("Assign the sound to play when the player resets for another reason.", this);
        }

        private void OnEnable()
        {
            Stain_system.OnTimerResetRequested += ResetClock;
            Stain_system.OnPlayerResetRequested += PlayRespawnSound;
        }

        private void Update()
        {
            if (_stoppedAtSixAm)
                return;

            _elapsedSeconds += Time.deltaTime;
            float cycleDuration = GameHoursUntilReset * SecondsPerInGameHour;
            if (_elapsedSeconds >= cycleDuration)
            {
                if (Stain_system.CleanedStainCount < Stain_system.StainsRequiredToEscape)
                {
                    _elapsedSeconds = 0f;
                    Stain_system.ResetProgress();
                    _player.TeleportTo(_startingPosition, _startingRotation, false);
                    if (_failedResetSound != null)
                        AudioSource.PlayClipAtPoint(_failedResetSound, _startingPosition);
                }
                else
                {
                    _elapsedSeconds = cycleDuration;
                    _stoppedAtSixAm = true;
                }
            }

            UpdateClockText();
        }

        private void OnDisable()
        {
            Stain_system.OnTimerResetRequested -= ResetClock;
            Stain_system.OnPlayerResetRequested -= PlayRespawnSound;
        }

        private void OnDestroy()
        {
            if (_canvasObject != null)
                Destroy(_canvasObject);
        }

        private void ResetClock()
        {
            _elapsedSeconds = 0f;
            _stoppedAtSixAm = false;
            UpdateClockText();
        }

        private void PlayRespawnSound()
        {
            if (_respawnSound == null)
                return;

            GameObject soundObject = new GameObject("Player Respawn Sound");
            DontDestroyOnLoad(soundObject);
            AudioSource audioSource = soundObject.AddComponent<AudioSource>();
            audioSource.clip = _respawnSound;
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.ignoreListenerPause = true;
            audioSource.Play();
            Destroy(soundObject, _respawnSound.length);
        }

        private void UpdateClockText()
        {
            if (_clockText == null)
                return;

            int totalMinutes = Mathf.FloorToInt(
                Mathf.Clamp01(_elapsedSeconds / (GameHoursUntilReset * SecondsPerInGameHour)) *
                GameHoursUntilReset * 60f);
            int hour = totalMinutes / 60;
            int minute = totalMinutes % 60;
            if (hour == 0)
                hour = 12;

            _clockText.text = $"{hour}:{minute:D2} AM";
        }
    }
}
