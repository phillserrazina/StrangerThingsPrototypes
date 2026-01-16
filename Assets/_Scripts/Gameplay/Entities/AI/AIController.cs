using UnityEngine;
using UnityEngine.AI;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private NavMeshAgent agent;

        private AIBrain brain;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new AIMovement(agent, config);

            if (config.name.Contains("Guard"))
            {
                Attack = new AttackHandler(this, Movement);
            }
            else if (config.name.Contains("Eleven"))
            {
                Attack = new ElevenAttackHandler(this, Movement);
            }

            base.OnAwake();

            brain = new AIBrain(this, config);
        }

        private void Update()
        {
            brain.Update(Time.deltaTime);
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);
        }
    }
}