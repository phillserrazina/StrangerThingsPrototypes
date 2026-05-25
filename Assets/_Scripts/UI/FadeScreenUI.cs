using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;

using StrangerThings.Gameplay.Systems;

namespace StrangerThings.UI
{
	public class FadeScreenUI : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Image image;
	
		public bool IsFading => fadeCoroutine != null;

		private Coroutine fadeCoroutine;
		private WorldSwapManager worldSwapManager;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
			image.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
			if (worldSwapManager == null)
			{
                worldSwapManager = FindFirstObjectByType<WorldSwapManager>();
            }

            worldSwapManager.OnWorldSwapStarted += WorldSwapManager_OnWorldSwapStarted;
            worldSwapManager.OnWorldSwapEnded += WorldSwapManager_OnWorldSwapEnded;
        }

        private void OnDisable()
        {
            worldSwapManager.OnWorldSwapStarted -= WorldSwapManager_OnWorldSwapStarted;
            worldSwapManager.OnWorldSwapEnded -= WorldSwapManager_OnWorldSwapEnded;
        }

        // METHODS
        public void FadeIn(float duration)
		{
            SetImageAlpha(0f);

            image.gameObject.SetActive(true);
			FadeToValue(1f, duration);
		}

		public void FadeOut(float duration)
		{
			SetImageAlpha(1f);

            image.CrossFadeAlpha(1f, 1f, true);
            FadeToValue(0f, duration);
        }

		private void SetImageAlpha(float alpha)
		{
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }

        public void FadeWhile(float fadeDuration, Func<bool> condition)
		{
			StartCoroutine(FadeWhileCoroutine(fadeDuration, condition));
		}

		private IEnumerator FadeWhileCoroutine(float fadeDuration, Func<bool> condition)
		{
			FadeIn(fadeDuration);
			yield return new WaitWhile(() => IsFading);

			yield return new WaitWhile(() => condition());

			FadeOut(fadeDuration);
		}

		private void FadeToValue(float value, float duration)
		{
			fadeCoroutine = StartCoroutine(FadeToValueCoroutine(value, duration));
		}

		private IEnumerator FadeToValueCoroutine(float value, float duration)
		{
			float t = 0f;
            float initialValue = image.color.a;

            while (t < 1f)
            {
				t += Time.deltaTime / duration;
                float result = Mathf.Lerp(initialValue, value, t);
                SetImageAlpha(result);
				yield return null;
            }

			fadeCoroutine = null;
        }

        // CALLBACKS
        private void WorldSwapManager_OnWorldSwapStarted()
        {
            FadeIn(0.5f);
        }

        private void WorldSwapManager_OnWorldSwapEnded()
        {
            FadeOut(0.5f);
        }
    }
}