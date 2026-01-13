using UnityEngine;
using UnityEngine.AI;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private GameObject[] projectiles;

        private AIBrain brain;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new AIMovement(agent, config);
            Attack = new ElevenAttackHandler(Movement, projectiles);

            base.OnAwake();

            brain = new AIBrain(this);
        }

        private void Update()
        {
            brain.Update(Time.deltaTime);
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);
        }
    }
}