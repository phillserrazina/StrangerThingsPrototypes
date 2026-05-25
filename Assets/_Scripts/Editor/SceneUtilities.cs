#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace StrangerThings.Editor
{
	public class SceneUtilities : MonoBehaviour 
	{
		// METHODS
		[MenuItem("Scene/Open/Main Menu", priority = 0)]
		static void OpenMainMenuScene()
		{
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
			    EditorSceneManager.OpenScene("Assets/_Scenes/Main Menu.unity");
            }
		}

        [MenuItem("Scene/Open/Hawkins", priority = 100)]
        static void OpenHawkins()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene("Assets/_Scenes/Hawkins.unity");
                LoadLogicScenes();
            }
        }

        [MenuItem("Scene/Open/Upside Down", priority = 105)]
        static void OpenUpsideDown()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene("Assets/_Scenes/Upside Down.unity");
                LoadLogicScenes();
            }
        }


        [MenuItem("Scene/Open/Load Logic Scenes", priority = 205)]
        static void LoadLogicScenes()
        {
            EditorSceneManager.OpenScene("Assets/_Scenes/Gameplay.unity", OpenSceneMode.Additive);
            EditorSceneManager.OpenScene("Assets/_Scenes/UI.unity", OpenSceneMode.Additive);
        }

        static void CloseScene(string sceneName)
        {
            var targetScene = EditorSceneManager.GetSceneByName(sceneName);

            if (targetScene != null)
            {
                EditorSceneManager.CloseScene(targetScene, true);
            }
        }
    }
}
#endif