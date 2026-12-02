using UnityEngine;

namespace Cart315.FirstPerson
{
    [RequireComponent(typeof(Collider))]
    [DisallowMultipleComponent]
    public class mall_exit : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            FPController player = other.GetComponentInParent<FPController>();
            if (player == null)
                return;

            if (Stain_system.CanEscape)
            {
                Stain_system.RequestGameWon();
                return;
            }

            Stain_system.ResetProgress();

            GameObject entrance = GameObject.Find("Entrance");
            if (entrance == null)
            {
                Debug.LogError("Could not find a GameObject named 'Entrance' to prevent leaving the mall.", this);
                return;
            }

            player.TeleportTo(entrance.transform);
        }
    }
}
