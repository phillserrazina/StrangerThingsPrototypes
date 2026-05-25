using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace StrangerThings.Gameplay.Systems
{
	public class WorldSwapManager : MonoBehaviour 
	{
		// VARIABLES
		public bool IsWorldSwapping { get; private set; } = false;

		public event Action OnWorldSwapStarted;
		public event Action OnWorldSwapEnded;

        // METHODS
        public void BeginWorldSwapping()
		{
			string currentSceneName = SceneManager.GetActiveScene().name;
			string nextSceneName = currentSceneName == "Hawkins" ? "Upside Down" : "Hawkins";

			Debug.Log(currentSceneName);
			Debug.Log(nextSceneName);
            StartCoroutine(WorldSwapCoroutine(currentSceneName, nextSceneName));
		}

		private IEnumerator WorldSwapCoroutine(string sceneToUnload, string sceneToLoad)
		{
			IsWorldSwapping = true;
			OnWorldSwapStarted?.Invoke();

            yield return new WaitForSeconds(1f);
			
			AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);
			yield return new WaitWhile(() => !loadOperation.isDone);

			AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneToUnload);
            yield return new WaitWhile(() => !unloadOperation.isDone);

			Scene scene = SceneManager.GetSceneByName(sceneToLoad);
			SceneManager.SetActiveScene(scene);

			IsWorldSwapping = false;
			OnWorldSwapEnded?.Invoke();
        }
    }
}