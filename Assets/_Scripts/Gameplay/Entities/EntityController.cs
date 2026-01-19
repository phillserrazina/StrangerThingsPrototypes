using System;

using UnityEngine;

using Lucerna.Entities;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public abstract class EntityController : EntityComponentManager, IDamageable
	{
        // VARIABLES
        [SerializeField] protected EntityConfigSO config;

        private EntityAnimationLibrary cachedAnimator;
		public EntityAnimationLibrary Animator
		{
			get
			{
				if (cachedAnimator == null)
				{
					cachedAnimator = Get<EntityAnimationLibrary>();
				}

				return cachedAnimator;
			}
		}

        public bool IsDead => health.CurrentHealth <= 0f;
        public float CurrentHealthPercentage => health.CurrentHealth / health.MaxHealth;

        protected EntityHealth health;
		protected IMovement movement;
		protected AttackHandler attack;
		protected AnimationHandler animations;

        public event Action OnTakeDamage;
        public event Action OnDeath;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            base.OnAwake();

			health = new EntityHealth(this, config);
            animations = new AnimationHandler(Animator, health, movement, attack, config);

            health.OnTakeDamage += EntityHealth_OnTakeDamage;
            health.OnDeath += EntityHealth_OnDeath;
        }

        protected virtual void OnDestroy()
        {
            health.OnTakeDamage -= EntityHealth_OnTakeDamage;
            health.OnDeath -= EntityHealth_OnDeath;

            animations.Dispose();
        }

        // METHODS
        public virtual void OnActivated() { }
		public virtual void OnDeactivated() { }

        public void TakeDamage(float damage)
        {
			health.TakeDamage(damage);
        }

        public void DealDamage(IDamageable damageable)
        {
            attack.DealDamage(damageable);
        }

        public void FinishAttack()
        {
            attack.FinishAttack();
        }

        public void Shoot(IDamageable target)
        {
            Gun equippedGun = GetComponentInChildren<Gun>();

            if (equippedGun != null)
            {
                equippedGun.Shoot(this, target);
            }
        }

        // CALLBACKS
        private void EntityHealth_OnTakeDamage()
        {
            attack.InterruptAttack();
            OnTakeDamage?.Invoke();
        }

        private void EntityHealth_OnDeath()
        {
            attack.AddAttackLock();
            movement.AddMovementLock();
            OnDeath?.Invoke();
        }
    }
}