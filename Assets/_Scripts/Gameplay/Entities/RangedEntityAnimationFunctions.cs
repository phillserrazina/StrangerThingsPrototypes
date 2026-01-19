using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class RangedEntityAnimationFunctions : MonoBehaviour 
	{
        // VARIABLES
        private EntityController controller;
        private PlayerController player;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            controller = GetComponentInParent<EntityController>();
        }

        // METHODS
        public void Shoot()
		{
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerController>();

                if (player == null)
                {
                    return;
                }
            }

            controller.Shoot(player);
		}

        public void FinishAttack()
        {
            controller.FinishAttack();
        }
	}
}