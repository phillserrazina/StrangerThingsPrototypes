using System;

using UnityEngine;
using UnityEngine.AI;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private NavMeshAgent agent;

        private AIBrain brain;

        public bool IsAttacking => attack.IsAttacking;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            movement = new AIMovement(agent, config);

            if (config.name.Contains("Guard"))
            {
                attack = new AttackHandler();
            }
            else if (config.name.Contains("Eleven"))
            {
                attack = new ElevenAttackHandler(this);
            }

            base.OnAwake();

            brain = new AIBrain(this, config);
        }

        private void Update()
        {
            brain.Update(Time.deltaTime);
            movement.Update(Time.deltaTime);
            animations.Update(Time.deltaTime);
        }

        // METHODS
        public void MoveTo(Vector3 position)
        {
            movement.ReceiveMovementInput(position);
        }

        public void Stop()
        {
            movement.Stop();
        }

        public void StartAttack(string attackName, EntityController target)
        {
            attack.StartAttack(attackName, target);
        }
    }
}