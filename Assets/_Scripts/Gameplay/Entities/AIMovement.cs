using System;

using UnityEngine;
using UnityEngine.AI;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
    public class AIMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed => agent.velocity.magnitude;

        private readonly EntityConfigSO config;
        private readonly NavMeshAgent agent;

        public event EventHandler OnArrival;

        private bool movementIsEnabled = true;

        // CONSTRUCTOR
        public AIMovement(NavMeshAgent agent, EntityConfigSO config)
        {
            this.agent = agent;
            this.config = config;

            agent.speed = config.MovementSpeed;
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
            if (movementIsEnabled)
            {
                MoveToPoint(input);
            }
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

        public void SetMovementEnabled(bool enabled)
        {
            movementIsEnabled = enabled;

            if (!movementIsEnabled)
            {
                Stop();
            }
        }
    }
}