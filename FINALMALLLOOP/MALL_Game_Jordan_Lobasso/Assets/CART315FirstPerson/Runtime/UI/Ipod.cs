using UnityEngine;

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Ipod : MonoBehaviour
    {
        [SerializeField] private Texture2D _ipodImage;

        private void Awake()
        {
            if (_ipodImage == null)
            {
                Debug.LogError("Assign the male-hand-holding image to the Ipod component.", this);
                enabled = false;
            }
        }

        private void OnGUI()
        {
            if (_ipodImage == null || Time.timeScale <= 0f)
                return;

            float imageHeight = Screen.height * 0.50f;
            float imageWidth = imageHeight * _ipodImage.width / _ipodImage.height;
            Rect imageRect = new Rect(
                0f,
                Screen.height - imageHeight + Screen.height * 0.06f,
                imageWidth,
                imageHeight);

            GUI.DrawTexture(imageRect, _ipodImage, ScaleMode.ScaleToFit, true);
        }
    }
}
