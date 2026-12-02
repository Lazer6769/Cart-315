using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cart315.FirstPerson
{
    public interface IStainInteraction
    {
        void Interact(FPController player);
    }

    [DisallowMultipleComponent]
    public class Stain_system : MonoBehaviour
    {
        public const int StainsRequiredToEscape = 20;

        private static readonly List<Stain_system> ActiveStainsInternal = new List<Stain_system>();

        public static IReadOnlyList<Stain_system> ActiveStains => ActiveStainsInternal;
        public static int CleanedStainCount { get; private set; }
        public static bool CanEscape => CleanedStainCount >= StainsRequiredToEscape;
        public static int RemainingStainsToClean
        {
            get
            {
                int remaining = 0;
                foreach (Stain_system stain in ActiveStainsInternal)
                {
                    if (stain != null &&
                        stain.TryGetComponent(out regular_stain regularStain) &&
                        !regularStain.IsCleaned)
                        remaining++;
                }
                return remaining;
            }
        }

        public static event Action<Stain_system> OnStainAppeared;
        public static event Action<Stain_system> OnStainInteracted;
        public static event Action<regular_stain> OnRegularStainCleaned;
        public static event Action<int> OnRemainingStainsChanged;
        public static event Action<int> OnCleanedStainCountChanged;
        public static event Action OnGameWon;
        public static event Action OnTimerResetRequested;
        public static event Action OnPlayerResetRequested;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRuntimeState()
        {
            ActiveStainsInternal.Clear();
            CleanedStainCount = 0;
            OnStainAppeared = null;
            OnStainInteracted = null;
            OnRegularStainCleaned = null;
            OnRemainingStainsChanged = null;
            OnCleanedStainCountChanged = null;
            OnGameWon = null;
            OnTimerResetRequested = null;
            OnPlayerResetRequested = null;
        }

        public float AppearanceTime { get; private set; }
        public float LastEvilReversionCheckTime { get; private set; }
        public float InteractionTime { get; private set; } = -1f;
        public bool HasBeenInteractedWith { get; private set; }

        private void OnEnable()
        {
            AppearanceTime = Time.time;
            LastEvilReversionCheckTime = AppearanceTime;
            InteractionTime = -1f;
            HasBeenInteractedWith = false;
            if (!ActiveStainsInternal.Contains(this))
                ActiveStainsInternal.Add(this);
            OnStainAppeared?.Invoke(this);
            OnRemainingStainsChanged?.Invoke(RemainingStainsToClean);
        }

        public void RecordEvilReversionCheck()
        {
            LastEvilReversionCheckTime = Time.time;
        }

        private void OnDisable()
        {
            ActiveStainsInternal.Remove(this);
            if (!TryGetComponent(out regular_stain regularStain) || !regularStain.IsCleaned)
                OnRemainingStainsChanged?.Invoke(RemainingStainsToClean);
        }

        public bool RecordInteraction()
        {
            if (HasBeenInteractedWith)
                return false;

            HasBeenInteractedWith = true;
            InteractionTime = Time.time;
            OnStainInteracted?.Invoke(this);
            return true;
        }

        public static void RecordRegularStainCleaned(regular_stain stain)
        {
            int previousCount = CleanedStainCount;
            CleanedStainCount = Mathf.Min(CleanedStainCount + 1, StainsRequiredToEscape);
            OnRegularStainCleaned?.Invoke(stain);
            if (CleanedStainCount != previousCount)
                OnCleanedStainCountChanged?.Invoke(CleanedStainCount);
            OnRemainingStainsChanged?.Invoke(RemainingStainsToClean);
        }

        public static void RequestGameWon()
        {
            if (CanEscape)
                OnGameWon?.Invoke();
        }

        public static void RemoveOtherNonRegularStains(Stain_system interactedStain)
        {
            Stain_system[] stains = ActiveStainsInternal.ToArray();
            foreach (Stain_system stain in stains)
            {
                if (stain == null ||
                    stain == interactedStain ||
                    stain.TryGetComponent(out regular_stain _))
                    continue;

                Destroy(stain.gameObject);
            }
        }

        public static void ResetProgress()
        {
            bool countChanged = CleanedStainCount != 0;
            CleanedStainCount = 0;
            if (countChanged)
                OnCleanedStainCountChanged?.Invoke(CleanedStainCount);
            OnRemainingStainsChanged?.Invoke(RemainingStainsToClean);
            RequestTimerReset();
        }

        public static void RequestTimerReset() => OnTimerResetRequested?.Invoke();

        public static void RequestPlayerReset() => OnPlayerResetRequested?.Invoke();
    }
}
