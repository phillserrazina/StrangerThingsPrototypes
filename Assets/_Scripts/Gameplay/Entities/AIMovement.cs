using System;

using UnityEngine;
using UnityEngine.AI;

namespace StrangerThings.Gameplay.Entities
{
    public class AIMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed => agent.velocity.magnitude;

        private readonly NavMeshAgent agent;

        public event EventHandler OnArrival;

        // CONSTRUCTOR
        public AIMovement(NavMeshAgent agent)
        {
            this.agent = agent;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            if (!agent.isStopped && agent.remainingDistance < agent.stoppingDistance + 0.1f)
            {
                agent.isStopped = true;
                OnArrival?.Invoke(this, EventArgs.Empty);
            }
        }

        // METHODS
        public void ReceiveMovementInput(Vector3 input)
        {
            MoveToPoint(input);
        }

        public void Stop()
        {
            agent.isStopped = true;
        }
        
        private void MoveToPoint(Vector3 point)
        {
            agent.isStopped = false;
            agent.SetDestination(point);
        }
    }
}