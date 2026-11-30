using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class regular_stain : MonoBehaviour, IStainInteraction
    {
        public bool IsCleaned { get; private set; }

        public void Interact(FPController player)
        {
            if (IsCleaned)
                return;

            IsCleaned = true;
            Stain_system.RecordRegularStainCleaned(this);
            Destroy(gameObject);
        }
    }
}
