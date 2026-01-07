using UnityEngine;
using UnityEngine.AI;

using Lucerna.Entities;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private EntityConfigSO config;

        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Transform goal;

        private IMovement movement;
        private AnimationHandler animations;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            base.OnAwake();

            movement = new AIMovement(agent, config);
            animations = new AnimationHandler(Animator, movement, config);
        }

        private void Start()
        {
            movement.ReceiveMovementInput(goal.position);
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);
            animations.Update(Time.deltaTime);
        }
    }
}