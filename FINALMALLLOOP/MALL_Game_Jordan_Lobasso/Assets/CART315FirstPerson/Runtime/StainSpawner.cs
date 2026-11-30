using System.Collections;
using UnityEngine;

namespace Cart315.FirstPerson
{
    [RequireComponent(typeof(BoxCollider))]
    [DisallowMultipleComponent]
    public class StainSpawner : MonoBehaviour
    {
        private const int PositionAttempts = 100;
        private const int CleanedStainsPerWeightIncrease = 5;
        private const float SpawnHeightTolerance = 0.0001f;

        [SerializeField] private float _spawnY = 0.5000035f;
        [SerializeField][Min(0)] private int _regularStainWeight = 5;
        [SerializeField][Min(0)] private int _badStainWeight = 2;
        [SerializeField][Min(0)] private int _evilStainWeight = 1;
        [SerializeField][Min(1)] private int _maxActiveStains = 8;
        [SerializeField][Min(0.1f)] private float _minSpawnIntervalSeconds = 5f;
        [SerializeField][Min(0.1f)] private float _maxSpawnIntervalSeconds = 10f;
        [SerializeField] private GameObject _regularStainPrefab;
        [SerializeField] private GameObject _badStainPrefab;
        [SerializeField] private GameObject _evilStainPrefab;

        private BoxCollider _spawnArea;

        private void Awake()
        {
            _spawnArea = GetComponent<BoxCollider>();
        }

        private void Start()
        {
            if (_spawnArea == null || !_spawnArea.enabled)
            {
                Debug.LogError("The Mall BoxCollider must be enabled to define the stain spawn area.", this);
                return;
            }

            if (!ValidatePrefab(_regularStainPrefab, _regularStainWeight, "regular_stain") ||
                !ValidatePrefab(_badStainPrefab, _badStainWeight, "bad_stain") ||
                !ValidatePrefab(_evilStainPrefab, _evilStainWeight, "Evil_stain"))
                return;

            if (_regularStainWeight + _badStainWeight + _evilStainWeight <= 0)
            {
                Debug.LogError("At least one stain spawn weight must be greater than zero.", this);
                return;
            }

            if (_maxActiveStains < 1)
            {
                Debug.LogError("The maximum active stain count must be at least one.", this);
                return;
            }

            StartCoroutine(SpawnStainsOverTime());
        }

        private bool ValidatePrefab(GameObject prefab, int weight, string stainName)
        {
            if (weight > 0 && prefab == null)
            {
                Debug.LogError($"Assign the {stainName} prefab before spawning stains.", this);
                return false;
            }

            if (weight > 0 && !prefab.TryGetComponent(out Stain_system _))
            {
                Debug.LogError($"The {stainName} prefab must have a Stain_system component.", this);
                return false;
            }

            return true;
        }

        private IEnumerator SpawnStainsOverTime()
        {
            while (true)
            {
                float minInterval = Mathf.Min(_minSpawnIntervalSeconds, _maxSpawnIntervalSeconds);
                float maxInterval = Mathf.Max(_minSpawnIntervalSeconds, _maxSpawnIntervalSeconds);
                yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

                while (GetActiveStainCount() >= _maxActiveStains)
                    yield return new WaitForSeconds(0.25f);

                if (!TryGetSpawnPosition(out Vector3 position))
                {
                    Debug.LogError(
                        $"Could not find a spawn position at Y={_spawnY} inside '{name}'.",
                        _spawnArea);
                    continue;
                }

                GameObject stain = Instantiate(GetRandomStainPrefab(), position, Quaternion.identity);
                stain.transform.SetParent(_spawnArea.transform, true);
            }
        }

        private int GetActiveStainCount()
        {
            int activeCount = 0;
            foreach (Stain_system stain in Stain_system.ActiveStains)
            {
                if (stain != null && stain.transform.IsChildOf(_spawnArea.transform))
                    activeCount++;
            }

            return activeCount;
        }

        private GameObject GetRandomStainPrefab()
        {
            int increasedWeight = Stain_system.CleanedStainCount / CleanedStainsPerWeightIncrease;
            int badStainWeight = _badStainWeight + increasedWeight;
            int evilStainWeight = _evilStainWeight + increasedWeight;
            int totalWeight = _regularStainWeight + badStainWeight + evilStainWeight;

            int roll = Random.Range(0, totalWeight);
            if (roll < _regularStainWeight)
                return _regularStainPrefab;

            roll -= _regularStainWeight;
            if (roll < badStainWeight)
                return _badStainPrefab;

            return _evilStainPrefab;
        }

        private bool TryGetSpawnPosition(out Vector3 position)
        {
            Bounds bounds = _spawnArea.bounds;
            for (int attempt = 0; attempt < PositionAttempts; attempt++)
            {
                Vector3 candidate = new Vector3(
                    Random.Range(bounds.min.x, bounds.max.x),
                    _spawnY,
                    Random.Range(bounds.min.z, bounds.max.z));

                if ((_spawnArea.ClosestPoint(candidate) - candidate).sqrMagnitude <=
                    SpawnHeightTolerance * SpawnHeightTolerance)
                {
                    position = candidate;
                    return true;
                }
            }

            position = default;
            return false;
        }
    }
}
