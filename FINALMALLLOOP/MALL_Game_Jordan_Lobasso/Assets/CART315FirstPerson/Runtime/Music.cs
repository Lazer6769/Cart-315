using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Music : MonoBehaviour
    {
        private const int TrackCount = 5;
        private const float MuffledCutoffFrequency = 900f;
        private const float VolumeStep = 0.1f;

        [SerializeField] private AudioClip[] _songs = new AudioClip[TrackCount];
        [SerializeField, Range(0f, 1f)] private float _musicVolume = 1f;

        private AudioSource[] _musicSources;
        private readonly List<AudioFilterState> _otherAudioFilters = new List<AudioFilterState>();
        private readonly HashSet<GameObject> _filteredAudioObjects = new HashSet<GameObject>();
        private int _currentTrackIndex;
        private bool _isPlaying;
        private bool _otherSoundsMuffled;

        private struct AudioFilterState
        {
            public AudioLowPassFilter Filter;
            public float OriginalCutoffFrequency;
            public bool WasEnabled;
            public bool WasAddedByMusic;
        }

        private void Awake()
        {
            if (_songs == null || _songs.Length != TrackCount)
            {
                Debug.LogError($"Assign exactly {TrackCount} songs to the Music component.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < _songs.Length; i++)
            {
                if (_songs[i] == null)
                {
                    Debug.LogError($"Assign a song to playlist slot {i + 1}.", this);
                    enabled = false;
                    return;
                }
            }

            _musicSources = new AudioSource[TrackCount];
            for (int i = 0; i < TrackCount; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.clip = _songs[i];
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                source.volume = _musicVolume;
                _musicSources[i] = source;
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
            {
                if (_isPlaying)
                    StopMusic();
                return;
            }

            if (_isPlaying && !_musicSources[_currentTrackIndex].isPlaying)
                StopMusic();

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                    StartMusic();
                if (mouse.rightButton.wasPressedThisFrame)
                    StopMusic();
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.eKey.wasPressedThisFrame)
                ChangeTrack(1);
            if (keyboard.qKey.wasPressedThisFrame)
                ChangeTrack(-1);
            if (keyboard.zKey.wasPressedThisFrame)
                ChangeVolume(-VolumeStep);
            if (keyboard.cKey.wasPressedThisFrame)
                ChangeVolume(VolumeStep);
        }

        private void Start()
        {
            StartFallbackAudio();
        }

        private void OnEnable()
        {
            Stain_system.OnTimerResetRequested += StopMusic;
        }

        private void OnDisable()
        {
            Stain_system.OnTimerResetRequested -= StopMusic;
            StopMusic();
        }

        private void StartMusic()
        {
            if (_isPlaying)
                return;

            PlaySelectedTrack();
        }

        private void ChangeTrack(int direction)
        {
            _currentTrackIndex = (_currentTrackIndex + direction + TrackCount) % TrackCount;
            if (_isPlaying)
                PlaySelectedTrack();
        }

        private void ChangeVolume(float change)
        {
            _musicVolume = Mathf.Clamp01(_musicVolume + change);
            foreach (AudioSource source in _musicSources)
                source.volume = _musicVolume;
        }

        private void PlaySelectedTrack()
        {
            foreach (AudioSource source in _musicSources)
                source.Stop();

            _musicSources[_currentTrackIndex].Play();
            _isPlaying = true;

            if (!_otherSoundsMuffled)
                MuffleOtherSounds();
        }

        private void StopMusic()
        {
            if (_musicSources != null)
            {
                foreach (AudioSource source in _musicSources)
                {
                    if (source != null)
                        source.Stop();
                }
            }

            _isPlaying = false;
            RestoreOtherSounds();
            StartFallbackAudio();
        }

        private void StartFallbackAudio()
        {
            foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (source == null ||
                    !source.isActiveAndEnabled ||
                    source.gameObject == gameObject ||
                    source.clip == null ||
                    !source.loop ||
                    source.isPlaying)
                    continue;

                source.Play();
            }
        }

        private void MuffleOtherSounds()
        {
            _otherAudioFilters.Clear();
            _filteredAudioObjects.Clear();

            foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (source == null ||
                    !source.isActiveAndEnabled ||
                    source.gameObject == gameObject ||
                    !_filteredAudioObjects.Add(source.gameObject))
                    continue;

                AudioLowPassFilter filter = source.GetComponent<AudioLowPassFilter>();
                bool wasAddedByMusic = filter == null;
                if (wasAddedByMusic)
                    filter = source.gameObject.AddComponent<AudioLowPassFilter>();

                _otherAudioFilters.Add(new AudioFilterState
                {
                    Filter = filter,
                    OriginalCutoffFrequency = filter.cutoffFrequency,
                    WasEnabled = filter.enabled,
                    WasAddedByMusic = wasAddedByMusic
                });

                filter.cutoffFrequency = MuffledCutoffFrequency;
                filter.enabled = true;
            }

            _otherSoundsMuffled = true;
        }

        private void RestoreOtherSounds()
        {
            foreach (AudioFilterState state in _otherAudioFilters)
            {
                if (state.Filter == null)
                    continue;

                if (state.WasAddedByMusic)
                    Destroy(state.Filter);
                else
                {
                    state.Filter.cutoffFrequency = state.OriginalCutoffFrequency;
                    state.Filter.enabled = state.WasEnabled;
                }
            }

            _otherAudioFilters.Clear();
            _filteredAudioObjects.Clear();
            _otherSoundsMuffled = false;
        }
    }
}
