using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class other_stain : MonoBehaviour, IStainInteraction
    {
        public void Interact(FPController player)
        {
            Stain_system.RequestTimerReset();
            Stain_system.RemoveOtherNonRegularStains(GetComponent<Stain_system>());

            GameObject entrance = GameObject.Find("Entrance");
            if (entrance == null)
            {
                Debug.LogError("Could not find a GameObject named 'Entrance' to teleport the player to.", this);
            }
            else
                player.TeleportTo(entrance.transform);

            Destroy(gameObject);
        }
    }
}
