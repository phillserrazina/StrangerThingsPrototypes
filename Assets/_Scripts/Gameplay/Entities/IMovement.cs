using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public interface IMovement
	{
        // VARIABLES
        public float CurrentSpeed { get; }

        // EXECUTION FUNCTIONS
        public virtual void Update(float deltaTime) { }
		public virtual void FixedUpdate(float deltaTime) { }

        // METHODS
        public void ReceiveMovementInput(Vector3 input);
		public void Stop();

        public virtual void SetMovementEnabled(bool enabled) { }
        public virtual void TeleportTo(Vector3 point, Quaternion? rotation = null) { }
    }
}