using UnityEngine;

using StrangerThings.Gameplay.Data;
using System;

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
            SetState(new AttackState(controller, currentTarget, config));

            controller.OnDeath += EntityController_OnDeath;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            if (currentTarget == null)
            {
                currentTarget = GetClosestTarget();
                SetState(new AttackState(controller, currentTarget, config));

                if (currentTarget == null)
                {
                    return;
                }
            }

            if (currentTarget.IsDead)
            {
                SetState(new IdleState(controller));
            }

            currentState?.Update(deltaTime);
        }

        // METHODS
        private PlayerController GetClosestTarget()
        {
            return MonoBehaviour.FindFirstObjectByType<PlayerController>();
        }

        protected void SetState(AIState state)
        {
            currentState?.Dispose();
            currentState = state;
        }

        // CALLBACKS
        private void EntityController_OnDeath()
        {
            SetState(new IdleState(controller));
            controller.OnDeath -= EntityController_OnDeath;
        }
    }

    public class AIState : IDisposable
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
        public virtual void Dispose() { }
    }

    public class IdleState : AIState
    {
        // CONSTRUCTOR
        public IdleState(AIController controller) : base(controller)
        {
            controller.Stop();
        }
    }

    public class AttackState : AIState
    {
        // VARIABLES
        protected readonly EntityController target;
        protected readonly EntityConfigSO config;

        private float currentCooldown = 0f;

        // CONSTRUCTOR
        public AttackState(AIController controller, EntityController target, EntityConfigSO config) : base(controller)
        {
            this.target = target;
            this.config = config;

            controller.OnTakeDamage += AIController_OnTakeDamage;
        }

        // EXECUTION FUNCTIONS
        public override void Update(float deltaTime)
        {
            base.Update(deltaTime);

            if (!controller.IsAttacking && Vector3.Distance(controller.transform.position, target.transform.position) > config.AttackRange)
            {
                //controller.MoveTo(target.transform.position);
                return;
            }

            controller.Stop();
            controller.transform.LookAt(target.transform.position);

            currentCooldown -= deltaTime;

            if (currentCooldown <= 0f)
            {
                controller.StartAttack("Attack", target);
                currentCooldown = config.AttackCooldown;
            }
        }

        public override void Dispose()
        {
            base.Dispose();

            controller.OnTakeDamage -= AIController_OnTakeDamage;
        }

        // CALLBACKS
        private void AIController_OnTakeDamage()
        {
            controller.Stop();
            currentCooldown = 2f;
        }
    }
}