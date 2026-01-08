using UnityEngine;
using UnityEngine.AI;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Transform goal;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new AIMovement(agent, config);
            Attack = new AttackHandler(Movement);
            
            base.OnAwake();
        }

        private void Start()
        {
            //Movement.ReceiveMovementInput(goal.position);
        }

        private void Update()
        {
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);
        }
    }
}