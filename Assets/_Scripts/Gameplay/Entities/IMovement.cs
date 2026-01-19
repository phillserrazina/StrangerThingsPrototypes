using System;

using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public interface IMovement
	{
        // VARIABLES
        public float CurrentSpeed { get; }

        public event Action OnBeganMoving;
        public event Action OnStoppedMoving;

        // EXECUTION FUNCTIONS
        public virtual void Update(float deltaTime) { }
		public virtual void FixedUpdate(float deltaTime) { }

        // METHODS
        public void ReceiveMovementInput(Vector3 input);
		public void Stop();

        public void TeleportTo(Vector3 point, Quaternion? rotation = null) { }
        public void AddMovementLock() { }
        public void RemoveMovementLock() { }
    }
}