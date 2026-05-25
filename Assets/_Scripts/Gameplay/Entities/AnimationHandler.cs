using System;

using UnityEngine;

using Lucerna.Entities;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class AnimationHandler : IDisposable
	{
		// VARIABLES
		private readonly EntityHealth health;
		protected readonly EntityAnimationLibrary animator;
        private readonly IMovement movement;
        private readonly AttackHandler attack;
		private readonly EntityConfigSO config;

		private float animationValue = 0f;

        // CONSTRUCTOR
        public AnimationHandler(EntityAnimationLibrary animator, EntityHealth health, IMovement movement, AttackHandler attack, EntityConfigSO config)
        {
            this.health = health;
            this.animator = animator;
			this.movement = movement;
            this.attack = attack;
            this.config = config;

            movement.OnBeganMoving += IMovement_OnBeganMoving;

            health.OnTakeDamage += EntityHealth_OnTakeDamage;
            health.OnDeath += EntityHealth_OnDeath;

            attack.OnAttackStarted += AttackHandler_OnAttackStarted;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
		{
            animationValue = Mathf.MoveTowards(animationValue, movement.CurrentSpeed, config.BlendSpeed * deltaTime);
            animator.UpdateAnimator("Speed", animationValue);
        }

        // METHODS
        public virtual void Dispose()
        {
            movement.OnBeganMoving -= IMovement_OnBeganMoving;

            health.OnTakeDamage -= EntityHealth_OnTakeDamage;
            health.OnDeath -= EntityHealth_OnDeath;

            attack.OnAttackStarted -= AttackHandler_OnAttackStarted;
        }

        // CALLBACKS
        private void IMovement_OnBeganMoving()
        {
            animator.Play("Locomotion", 0.1f);
        }

        private void EntityHealth_OnTakeDamage()
        {
            if (movement.CurrentSpeed > 0f)
            {
                return;
            }

            animator.Play("Take Damage", 0.1f, 0.2f, true);
        }

        private void EntityHealth_OnDeath()
        {
            animator.Play("Death", 0.1f, 0.5f);
        }

        private void AttackHandler_OnAttackStarted(string attackName)
        {
            animator.Play(attackName, 0.1f, startOverIfAlreadyPlaying: true);
        }
    }
}