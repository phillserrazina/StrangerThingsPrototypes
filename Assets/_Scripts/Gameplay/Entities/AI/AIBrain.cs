using UnityEngine;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class AIBrain 
	{
        // VARIABLES
        private EntityController currentTarget;

        private readonly AIController controller;
        private readonly EntityConfigSO config;

        private AIState currentState;

        // CONSTRUCTOR
        public AIBrain(AIController controller, EntityConfigSO config)
        {
            this.controller = controller;
            this.config = config;

            currentTarget = GetClosestTarget();
            currentState = new AttackState(controller, currentTarget, config);

            controller.Health.OnDeath += EntityHealth_OnDeath;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            if (currentTarget == null)
            {
                currentTarget = GetClosestTarget();
                currentState = new AttackState(controller, currentTarget, config);

                if (currentTarget == null)
                {
                    return;
                }
            }

            if (currentTarget.Health.CurrentHealth <= 0f)
            {
                currentState = new IdleState(controller);
            }

            currentState?.Update(deltaTime);
        }

        // METHODS
        private PlayerController GetClosestTarget()
        {
            return MonoBehaviour.FindFirstObjectByType<PlayerController>();
        }

        // CALLBACKS
        private void EntityHealth_OnDeath()
        {
            currentState = new IdleState(controller);
        }
    }

    public class AIState
    {
        // VARIABLES
        protected readonly AIController controller;

        // CONSTRUCTOR
        public AIState(AIController controller)
        {
            this.controller = controller;
        }

        // EXECUTION FUNCTIONS
        public virtual void Update(float deltaTime) { }
    }

    public class IdleState : AIState
    {
        // CONSTRUCTOR
        public IdleState(AIController controller) : base(controller)
        {
            controller.Movement.Stop();
        }
    }

    public class AttackState : AIState
    {
        // VARIABLES
        protected readonly EntityController target;
        protected readonly EntityConfigSO config;

        private readonly float cooldown = 3f;
        private float currentCooldown = 0f;

        // CONSTRUCTOR
        public AttackState(AIController controller, EntityController target, EntityConfigSO config) : base(controller)
        {
            this.target = target;
            this.config = config;
        }

        // EXECUTION FUNCTIONS
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            if (!controller.Attack.IsAttacking && Vector3.Distance(controller.transform.position, target.transform.position) > config.AttackRange)
            {
                controller.Movement.ReceiveMovementInput(target.transform.position);
                return;
            }

            controller.Movement.Stop();
            controller.transform.LookAt(target.transform.position);

            currentCooldown -= deltaTime;

            if (currentCooldown <= 0f)
            {
                controller.Attack.StartAttack("Attack", target);
                currentCooldown = cooldown;
            }
        }
    }
}