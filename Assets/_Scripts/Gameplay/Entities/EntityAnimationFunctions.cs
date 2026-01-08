using System.Collections;

using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class EntityAnimationFunctions : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Collider hitBox;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            hitBox.gameObject.SetActive(false);
        }

        // METHODS
        public void ActivateHitBox()
		{
			StartCoroutine(ActivateHitBoxCoroutine());
		}

		private IEnumerator ActivateHitBoxCoroutine()
		{
			hitBox.gameObject.SetActive(true);

			yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            hitBox.gameObject.SetActive(false);
        }
    }
}