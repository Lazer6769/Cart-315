using UnityEngine;
using UnityEngine.InputSystem;

namespace Cart315.FirstPerson
{
    public class PauseMenu : MonoBehaviour
    {
        private bool _isPaused;
        private bool _showHowToPlay;
        private Vector2 _instructionsScrollPosition;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreatePauseMenu()
        {
            if (FindFirstObjectByType<PauseMenu>() != null)
                return;

            GameObject pauseMenuObject = new GameObject("Pause Menu");
            DontDestroyOnLoad(pauseMenuObject);
            pauseMenuObject.AddComponent<PauseMenu>();
        }

        private void Update()
        {
            if (FindFirstObjectByType<MainMenu>() != null)
                return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (_isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }

        private void OnGUI()
        {
            if (!_isPaused)
                return;

            Color previousColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 8, 48, 120),
                fontStyle = FontStyle.Bold
            };
            float titleTop = _showHowToPlay ? Screen.height * 0.08f : Screen.height * 0.22f;
            float titleHeight = _showHowToPlay ? Screen.height * 0.18f : Screen.height * 0.2f;
            GUI.Label(
                new Rect(Screen.width * 0.05f, titleTop, Screen.width * 0.9f, titleHeight),
                _showHowToPlay ? "HOW TO PLAY" : "PAUSED",
                titleStyle);

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.height / 24, 24, 42),
                fontStyle = FontStyle.Bold
            };
            float buttonWidth = Mathf.Clamp(Screen.width * 0.22f, 180f, 320f);
            float buttonHeight = Mathf.Clamp(Screen.height * 0.1f, 64f, 96f);
            float buttonX = (Screen.width - buttonWidth) * 0.5f;
            float buttonY = Screen.height * 0.55f;

            if (_showHowToPlay)
            {
                GUIStyle instructionsStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = Mathf.Clamp(Screen.height / 48, 16, 24),
                    wordWrap = true
                };
                const string instructions =
                    "Move: W A S D    Look: Mouse\nSprint: Left Shift    Jump: Space\nInteract with stains: F\n\n" +
                    "Clean all 20 stains to escape.\nUncleaned stains worsen every 15 seconds:\n\n" +
                    "Play music by pressing the left mouse button\nStop music by pressing the right mouse button\n" +
                    "Press Q or E to change the music track\nPress Z or C to change the music volume\n\n" + 
                    "Get 20 stains cleaned before the clock hits 6:00 AM, you do not want to know what happens when you don't get 20 stains cleaned before 6:00 AM\n\n";
                Rect instructionsRect = new Rect(
                    Screen.width * 0.1f,
                    Screen.height * 0.27f,
                    Screen.width * 0.8f,
                    Screen.height * 0.48f);
                float contentWidth = Mathf.Max(0f, instructionsRect.width - 24f);
                float contentHeight = instructionsStyle.CalcHeight(new GUIContent(instructions), contentWidth);
                Rect contentRect = new Rect(0f, 0f, contentWidth, contentHeight);
                _instructionsScrollPosition = GUI.BeginScrollView(
                    instructionsRect,
                    _instructionsScrollPosition,
                    contentRect);
                GUI.Label(
                    contentRect,
                    instructions,
                    instructionsStyle);
                GUI.EndScrollView();

                if (GUI.Button(
                        new Rect(
                            buttonX,
                            Screen.height - buttonHeight - Mathf.Clamp(Screen.height * 0.04f, 12f, 24f),
                            buttonWidth,
                            buttonHeight),
                        "Back",
                        buttonStyle))
                    _showHowToPlay = false;

                GUI.color = previousColor;
                return;
            }

            if (GUI.Button(new Rect(buttonX, buttonY, buttonWidth, buttonHeight), "Play", buttonStyle))
                ResumeGame();

            if (GUI.Button(
                    new Rect(buttonX, buttonY + buttonHeight + 16f, buttonWidth, buttonHeight),
                    "HowToPlay",
                    buttonStyle))
                _showHowToPlay = true;

            GUI.color = previousColor;
        }

        private void PauseGame()
        {
            _isPaused = true;
            _showHowToPlay = false;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void ResumeGame()
        {
            _isPaused = false;
            _showHowToPlay = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDestroy()
        {
            if (!_isPaused)
                return;

            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
