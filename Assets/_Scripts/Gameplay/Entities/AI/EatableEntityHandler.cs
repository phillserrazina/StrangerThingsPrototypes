using System.Collections;

using UnityEngine;

using DG.Tweening;

using StrangerThings.Gameplay.Environment;

namespace StrangerThings.Gameplay.Entities
{
    [RequireComponent(typeof(EntityController))]
	public class EatableEntityHandler : MonoBehaviour, IInteractable
	{
        // VARIABLES
		[SerializeField] private Transform eatingPoint;
		[SerializeField] private Transform lookAtPoint;
		[SerializeField] private float deathDelay = 6.3f;

        private EntityController controller;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            controller = GetComponent<EntityController>();
        }

        // METHODS
        public bool Interact(EntityController entity)
        {
            if (controller.Health.CurrentHealth > 0)
            {
                return false;
            }

            if (!controller.Animator.IsPlaying("Death"))
            {
                return false;
            }

            if (controller.Animator.IsActivelyPlaying())
            {
                return false;
            }

            entity.StartCoroutine(EatSequenceCoroutine(entity));
            return true;
        }

		private IEnumerator EatSequenceCoroutine(EntityController entity)
		{
            entity.Movement.SetMovementEnabled(false);

            Vector3 lookPosition = lookAtPoint.position;
            lookPosition.y = 0f;

            Vector3 eatingPosition = eatingPoint.position;
            eatingPosition.y = 0f;

            Quaternion lookRotation = Quaternion.LookRotation(lookPosition - eatingPosition, Vector3.up);

            entity.transform.DOMove(eatingPosition, 0.2f);
            entity.transform.DORotate(lookRotation.eulerAngles, 0.2f);
            entity.Animator.Play("Bite Floor", 0.2f);

            yield return new WaitForSeconds(deathDelay);

            Destroy(gameObject);

            yield return new WaitWhile(() => entity.Animator.IsPlaying("Bite Floor"));

            entity.Movement.SetMovementEnabled(true);
        }
    }
}