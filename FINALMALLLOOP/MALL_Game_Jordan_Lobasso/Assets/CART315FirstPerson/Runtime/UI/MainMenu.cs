using UnityEngine;

namespace Cart315.FirstPerson
{
    public class MainMenu : MonoBehaviour
    {
        private bool _hasStarted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateMainMenu()
        {
            ShowMainMenu();
        }

        public static void ShowMainMenu()
        {
            MainMenu mainMenu = FindFirstObjectByType<MainMenu>();
            if (mainMenu != null)
            {
                mainMenu.ShowMenu();
                return;
            }

            GameObject menuObject = new GameObject("Main Menu");
            DontDestroyOnLoad(menuObject);
            menuObject.AddComponent<MainMenu>();
        }

        private void Awake() => ShowMenu();

        private void ShowMenu()
        {
            _hasStarted = false;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnGUI()
        {
            if (_hasStarted)
                return;

            Color previousColor = GUI.color;
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 8, 48, 120),
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            GUI.Label(
                new Rect(Screen.width * 0.05f, Screen.height * 0.22f, Screen.width * 0.9f, Screen.height * 0.2f),
                "Midnight_Clean",
                titleStyle);

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 24, 24, 42),
                fontStyle = FontStyle.Bold
            };
            float buttonWidth = Mathf.Clamp(Screen.width * 0.22f, 180f, 320f);
            float buttonHeight = Mathf.Clamp(Screen.height * 0.1f, 64f, 96f);
            Rect buttonRect = new Rect(
                (Screen.width - buttonWidth) * 0.5f,
                Screen.height * 0.55f,
                buttonWidth,
                buttonHeight);

            if (GUI.Button(buttonRect, "Play", buttonStyle))
                StartGame();

            GUI.color = previousColor;
        }

        private void StartGame()
        {
            _hasStarted = true;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Destroy(gameObject);
        }
    }
}
