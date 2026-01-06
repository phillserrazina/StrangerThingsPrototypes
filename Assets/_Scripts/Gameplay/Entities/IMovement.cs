using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public interface IMovement
	{
		// EXECUTION FUNCTIONS
		public virtual void Update(float deltaTime) { }
		public virtual void FixedUpdate(float deltaTime) { }

        // METHODS
        public void ReceiveMovementInput(Vector3 input);
		public void Stop();
	}
}