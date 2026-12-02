using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class regular_stain : MonoBehaviour, IStainInteraction
    {
        [SerializeField] private AudioClip _cleanSound;

        public bool IsCleaned { get; private set; }

        public void Interact(FPController player)
        {
            if (IsCleaned)
                return;

            IsCleaned = true;
            if (_cleanSound != null)
                AudioSource.PlayClipAtPoint(_cleanSound, transform.position);
            Stain_system.RecordRegularStainCleaned(this);
            Destroy(gameObject);
        }
    }
}
