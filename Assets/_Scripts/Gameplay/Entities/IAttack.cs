using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public interface IAttack 
	{
		// VARIABLES

		// EXECUTION FUNCTIONS

		// METHODS
		public void StartAttack(string attackName, IDamageable target);
		public virtual void FinishAttack() { }

        // CALLBACKS

        // HELPER CLASSES
    }
}