using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class bad_stain : MonoBehaviour, IStainInteraction
    {
        [SerializeField][Min(0.1f)] private float _lifetimeSeconds = 15f;

        private void OnEnable()
        {
            Destroy(gameObject, _lifetimeSeconds);
        }

        public void Interact(FPController player)
        {
            Stain_system.ResetProgress();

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
