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

        private EntityController controller;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            controller = GetComponent<EntityController>();
        }

        // METHODS
        public bool Interact(EntityController entity)
        {
            if (!controller.IsDead)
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

            (entity as PlayerController).TryToEat(this, eatingPoint, lookAtPoint);
            return true;
        }
    }
}