using UnityEngine;
using UnityEngine.AI;

using Lucerna.Entities;

namespace StrangerThings.Gameplay.Entities
{
	public class AIController : EntityController
	{
        // VARIABLES
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Transform goal;

        private AIMovement movement;
        private float animationValue = 0f;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            movement = new AIMovement(agent);
        }

        private void Start()
        {
            movement.ReceiveMovementInput(goal.position);
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);

            animationValue = Mathf.Lerp(animationValue, movement.CurrentSpeed, 5f * Time.deltaTime);
            Animator.UpdateAnimator("Speed", movement.CurrentSpeed);
        }

        // METHODS

        // CALLBACKS

        // HELPER CLASSES
    }
}