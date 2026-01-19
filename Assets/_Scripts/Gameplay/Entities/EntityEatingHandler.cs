using System;
using System.Collections;

using DG.Tweening;

using UnityEngine;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class EntityEatingHandler 
	{
        // VARIABLES
        private readonly PlayerController controller;
        private readonly EntityConfigSO config;

        public event Action<EatableEntityHandler> OnBeganEating;
        public event Action<EatableEntityHandler> OnEntityEaten;
        public event Action OnFinishedEating;

        // CONSTRUCTOR
        public EntityEatingHandler(PlayerController controller, EntityConfigSO config)
        {
            this.controller = controller;
            this.config = config;
        }

        // METHODS
        public void Eat(EatableEntityHandler target, Transform eatPoint, Transform lookAtPoint)
		{
            controller.StartCoroutine(EatSequenceCoroutine(target, eatPoint, lookAtPoint));
        }

        private IEnumerator EatSequenceCoroutine(EatableEntityHandler target, Transform eatPoint, Transform lookAtPoint)
        {
            OnBeganEating?.Invoke(target);

            Vector3 lookPosition = lookAtPoint.position;
            lookPosition.y = 0f;

            Vector3 eatingPosition = eatPoint.position;
            eatingPosition.y = 0f;

            Quaternion lookRotation = Quaternion.LookRotation(lookPosition - eatingPosition, Vector3.up);

            controller.Animator.Play("Bite Floor", 0.2f);
            controller.transform.DOMove(eatingPosition, 0.2f);
            controller.transform.DORotate(lookRotation.eulerAngles, 0.2f);

            yield return new WaitForSeconds(config.EatingDestroyDelay);

            OnEntityEaten?.Invoke(target);
            MonoBehaviour.Destroy(target.gameObject);

            yield return new WaitWhile(() => controller.Animator.IsPlaying("Bite Floor"));

            OnFinishedEating?.Invoke();
        }
    }
}