using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public interface IAttack 
	{
		// VARIABLES

		// EXECUTION FUNCTIONS

		// METHODS
		public void StartAttack();
		public virtual void FinishAttack() { }

        // CALLBACKS

        // HELPER CLASSES
    }
}