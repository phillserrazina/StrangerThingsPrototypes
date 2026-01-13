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

		public EntityHealth Health { get; protected set; }
		public IMovement Movement { get; protected set; }
		public AttackHandler Attack { get; protected set; }
		public AnimationHandler Animations { get; protected set; }

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            base.OnAwake();

			Health = new EntityHealth(this, config);
            Animations = new AnimationHandler(Animator, Health, Movement, Attack, config);
        }

        protected virtual void OnDestroy()
        {
			Animations.CleanUp();
        }

        // METHODS
        public virtual void OnActivated() { }
		public virtual void OnDeactivated() { }

        public void TakeDamage(float damage)
        {
			Health.TakeDamage(damage);
        }
    }
}