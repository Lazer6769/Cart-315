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
        private const float BathroomBoundaryTolerance = 0.01f;
        private const float BathroomSpawnChance = 0.25f;
        private const float EvilStainExpirationSeconds = 60f;
        private const float EvilStainReversionChance = 0.05f;

        [SerializeField] private float _spawnY = 0.5000035f;
        [SerializeField][Min(0)] private int _regularStainWeight = 10;
        [SerializeField][Min(0)] private int _otherStainWeight = 5;
        [SerializeField][Min(0)] private int _badStainWeight = 2;
        [SerializeField][Min(0)] private int _evilStainWeight = 1;
        [SerializeField][Min(1)] private int _maxActiveStains = 8;
        [SerializeField][Min(0.1f)] private float _minSpawnIntervalSeconds = 5f;
        [SerializeField][Min(0.1f)] private float _maxSpawnIntervalSeconds = 10f;
        [SerializeField][Min(0.1f)] private float _degradationIntervalSeconds = 30f;
        [SerializeField] private GameObject _regularStainPrefab;
        [SerializeField] private GameObject _badStainPrefab;
        [SerializeField] private GameObject _evilStainPrefab;
        [SerializeField] private GameObject _otherStainPrefab;

        private BoxCollider _spawnArea;
        private Bounds _bathroomBounds;
        private MeshCollider[] _bathroomMeshColliders;
        private bool _isReady;
        private bool _fallbackSpawnPositionErrorLogged;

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

            GameObject mall = GameObject.Find("MALL");
            if (!Bathroom.TryGetWorldBounds(
                    mall != null ? mall.transform : null,
                    out _bathroomBounds,
                    out _bathroomMeshColliders))
            {
                Debug.LogError("Could not find a renderable 'bathroom' object inside 'MALL'.", this);
                return;
            }

            bool hasEnabledBathroomMeshCollider = false;
            foreach (MeshCollider meshCollider in _bathroomMeshColliders)
            {
                if (meshCollider != null &&
                    !meshCollider.convex &&
                    meshCollider.enabled &&
                    meshCollider.gameObject.activeInHierarchy)
                {
                    hasEnabledBathroomMeshCollider = true;
                    break;
                }
            }

            if (!hasEnabledBathroomMeshCollider)
            {
                Debug.LogError(
                    "The bathroom needs an enabled non-convex MeshCollider to constrain bathroom stain spawns.",
                    this);
                return;
            }

            if (!ValidatePrefab<regular_stain>(_regularStainPrefab, "regular_stain") ||
                !ValidatePrefab<other_stain>(_otherStainPrefab, "other_stain") ||
                !ValidatePrefab<bad_stain>(_badStainPrefab, "bad_stain") ||
                !ValidatePrefab<Evil_stain>(_evilStainPrefab, "Evil_stain"))
                return;

            if (_regularStainWeight + _otherStainWeight + _badStainWeight + _evilStainWeight <= 0)
            {
                Debug.LogError("At least one stain spawn weight must be greater than zero.", this);
                return;
            }

            if (_maxActiveStains < 1)
            {
                Debug.LogError("The maximum active stain count must be at least one.", this);
                return;
            }

            if (_degradationIntervalSeconds <= 0f)
            {
                Debug.LogError("The stain degradation interval must be greater than zero.", this);
                return;
            }

            _isReady = true;
            StartCoroutine(SpawnStainsOverTime());
        }

        private void Update()
        {
            if (!_isReady)
                return;

            for (int i = Stain_system.ActiveStains.Count - 1; i >= 0; i--)
            {
                Stain_system stain = Stain_system.ActiveStains[i];
                if (stain == null || !stain.transform.IsChildOf(_spawnArea.transform))
                    continue;

                if (stain.TryGetComponent(out Evil_stain _))
                {
                    if (Time.time - stain.LastEvilReversionCheckTime >= _degradationIntervalSeconds)
                    {
                        stain.RecordEvilReversionCheck();
                        if (Random.value < EvilStainReversionChance)
                        {
                            ReplaceStain(stain, _regularStainPrefab);
                            continue;
                        }
                    }

                    if (Time.time - stain.AppearanceTime >= EvilStainExpirationSeconds)
                        Destroy(stain.gameObject);
                    continue;
                }

                if (Time.time - stain.AppearanceTime < _degradationIntervalSeconds)
                    continue;

                if (TryGetNextStagePrefab(stain, out GameObject nextStagePrefab))
                    ReplaceStain(stain, nextStagePrefab);
            }

            EnsureRegularStainExists();
        }

        private bool ValidatePrefab<TStain>(GameObject prefab, string stainName)
            where TStain : Component
        {
            if (prefab == null)
            {
                Debug.LogError($"Assign the {stainName} prefab before spawning stains.", this);
                return false;
            }

            if (!prefab.TryGetComponent(out Stain_system _) ||
                !prefab.TryGetComponent(out TStain _))
            {
                Debug.LogError(
                    $"The {stainName} prefab must have Stain_system and {typeof(TStain).Name} components.",
                    this);
                return false;
            }

            return true;
        }

        private bool TryGetNextStagePrefab(Stain_system stain, out GameObject nextStagePrefab)
        {
            if (stain.TryGetComponent(out regular_stain _))
            {
                nextStagePrefab = _otherStainPrefab;
                return true;
            }

            if (stain.TryGetComponent(out other_stain _))
            {
                nextStagePrefab = _badStainPrefab;
                return true;
            }

            if (stain.TryGetComponent(out bad_stain _))
            {
                nextStagePrefab = _evilStainPrefab;
                return true;
            }

            nextStagePrefab = null;
            return false;
        }

        private void ReplaceStain(Stain_system stain, GameObject nextStagePrefab)
        {
            Transform stainTransform = stain.transform;
            GameObject replacement = Instantiate(
                nextStagePrefab,
                stainTransform.position,
                stainTransform.rotation,
                stainTransform.parent);
            replacement.transform.localScale = stainTransform.localScale;
            Destroy(stain.gameObject);
        }

        private void EnsureRegularStainExists()
        {
            int activeCount = 0;
            Stain_system oldestEvilStain = null;
            Stain_system oldestNonRegularStain = null;

            foreach (Stain_system stain in Stain_system.ActiveStains)
            {
                if (stain == null || !stain.transform.IsChildOf(_spawnArea.transform))
                    continue;

                activeCount++;
                if (stain.TryGetComponent(out regular_stain regularStain))
                {
                    if (!regularStain.IsCleaned)
                        return;
                    continue;
                }

                if (oldestNonRegularStain == null ||
                    stain.AppearanceTime < oldestNonRegularStain.AppearanceTime)
                    oldestNonRegularStain = stain;

                if (stain.TryGetComponent(out Evil_stain _) &&
                    (oldestEvilStain == null ||
                     stain.AppearanceTime < oldestEvilStain.AppearanceTime))
                    oldestEvilStain = stain;
            }

            if (activeCount >= _maxActiveStains)
            {
                Stain_system stainToReplace = oldestEvilStain ?? oldestNonRegularStain;
                if (stainToReplace != null)
                {
                    ReplaceStain(stainToReplace, _regularStainPrefab);
                    _fallbackSpawnPositionErrorLogged = false;
                }
                return;
            }

            if (!TryGetSpawnPosition(out Vector3 position))
            {
                if (!_fallbackSpawnPositionErrorLogged)
                {
                    Debug.LogError(
                        $"Could not find a spawn position for the guaranteed regular stain at Y={_spawnY} inside '{name}'.",
                        _spawnArea);
                    _fallbackSpawnPositionErrorLogged = true;
                }
                return;
            }

            GameObject regularStainObject = Instantiate(_regularStainPrefab, position, Quaternion.identity);
            regularStainObject.transform.SetParent(_spawnArea.transform, true);
            _fallbackSpawnPositionErrorLogged = false;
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
            int totalWeight = _regularStainWeight + _otherStainWeight + badStainWeight + evilStainWeight;

            int roll = Random.Range(0, totalWeight);
            if (roll < _regularStainWeight)
                return _regularStainPrefab;

            roll -= _regularStainWeight;
            if (roll < _otherStainWeight)
                return _otherStainPrefab;

            roll -= _otherStainWeight;
            if (roll < badStainWeight)
                return _badStainPrefab;

            return _evilStainPrefab;
        }

        private bool TryGetSpawnPosition(out Vector3 position)
        {
            bool spawnInBathroom = Random.value < BathroomSpawnChance;
            Bounds bounds = spawnInBathroom ? _bathroomBounds : _spawnArea.bounds;
            for (int attempt = 0; attempt < PositionAttempts; attempt++)
            {
                Vector3 candidate = new Vector3(
                    Random.Range(bounds.min.x, bounds.max.x),
                    _spawnY,
                    Random.Range(bounds.min.z, bounds.max.z));

                if (spawnInBathroom)
                {
                    if (!IsInsideBathroomMesh(candidate))
                        continue;

                    position = candidate;
                    return true;
                }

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

        private bool IsInsideBathroomMesh(Vector3 candidate)
        {
            foreach (MeshCollider meshCollider in _bathroomMeshColliders)
            {
                if (meshCollider == null ||
                    meshCollider.convex ||
                    !meshCollider.enabled ||
                    !meshCollider.gameObject.activeInHierarchy)
                    continue;

                Vector3 closestPoint = meshCollider.ClosestPoint(candidate);
                float deltaX = closestPoint.x - candidate.x;
                float deltaZ = closestPoint.z - candidate.z;
                if (deltaX * deltaX + deltaZ * deltaZ <=
                    BathroomBoundaryTolerance * BathroomBoundaryTolerance)
                    return true;
            }

            return false;
        }
    }
}
