using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Cart315.FirstPerson
{
    [DisallowMultipleComponent]
    public class Evil_stain : MonoBehaviour, IStainInteraction
    {
        private bool _restartStarted;

        public void Interact(FPController player)
        {
            if (_restartStarted)
                return;

            _restartStarted = true;
            Stain_system.ResetProgress();
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
            {
                Stain_system.RequestPlayerReset();
                MainMenu.ShowMainMenu();
                SceneManager.LoadScene(activeScene.buildIndex);
                return;
            }

#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(activeScene.path))
            {
                Stain_system.RequestPlayerReset();
                MainMenu.ShowMainMenu();
                EditorSceneManager.LoadSceneInPlayMode(
                    activeScene.path,
                    new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif

            Debug.LogError($"Cannot restart the active scene '{activeScene.name}' because it is not in Build Settings.", this);
        }
    }
}
