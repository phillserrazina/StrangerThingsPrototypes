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

        private AIMovement movementHandler;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            movementHandler = new AIMovement(agent);
        }

        private void Start()
        {
            movementHandler.ReceiveMovementInput(goal.position);
        }

        private void Update()
        {
            movementHandler.Update(Time.deltaTime);
            Animator.UpdateAnimator("Speed", movementHandler.CurrentSpeed);
            Debug.Log($"Speed: " + movementHandler.CurrentSpeed);
        }

        // METHODS

        // CALLBACKS

        // HELPER CLASSES
    }
}