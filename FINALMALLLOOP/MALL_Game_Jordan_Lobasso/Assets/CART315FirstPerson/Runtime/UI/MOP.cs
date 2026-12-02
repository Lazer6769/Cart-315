using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class MOP : MonoBehaviour
    {
        [SerializeField] private Texture2D _broomImage;

        private void Awake()
        {
            if (_broomImage == null)
            {
                Debug.LogError("Assign the hand-holding-broom image to the MOP component.", this);
                enabled = false;
            }
        }

        private void OnGUI()
        {
            if (_broomImage == null || Time.timeScale <= 0f)
                return;

            float imageHeight = Screen.height * 0.72f;
            float imageWidth = imageHeight * _broomImage.width / _broomImage.height;
            Rect imageRect = new Rect(
                Screen.width - imageWidth,
                Screen.height - imageHeight + Screen.height * 0.06f,
                imageWidth,
                imageHeight);

            GUI.DrawTexture(imageRect, _broomImage, ScaleMode.ScaleToFit, true);
        }
    }
}
