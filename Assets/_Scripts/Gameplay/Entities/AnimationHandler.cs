using UnityEngine;

using Lucerna.Entities;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class AnimationHandler
	{
		// VARIABLES
		private readonly EntityAnimationLibrary animator;
		private readonly IMovement movement;
		private readonly EntityConfigSO config;

		private float animationValue = 0f;

        // CONSTRUCTOR
        public AnimationHandler(EntityAnimationLibrary animator, IMovement movement, EntityConfigSO config)
        {
            this.animator = animator;
			this.movement = movement;
            this.config = config;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
		{
            animationValue = Mathf.MoveTowards(animationValue, movement.CurrentSpeed, config.BlendSpeed * deltaTime);
            animator.UpdateAnimator("Speed", animationValue);
        }
	}
}