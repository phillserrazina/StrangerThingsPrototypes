using System.Linq;

using UnityEngine;

using StrangerThings.Gameplay.Data;
using StrangerThings.Gameplay.Environment;

namespace StrangerThings.Gameplay.Entities
{
	public class EntityInteractionHandler
	{
		// VARIABLES
		private IInteractable currentInteractable;

		private readonly EntityController controller;
		private readonly EntityConfigSO config;

        // CONSTRUCTOR
        public EntityInteractionHandler(EntityController controller, EntityConfigSO config)
        {
            this.controller = controller;
			this.config = config;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
		{
			Collider[] nearbyColliders = Physics.OverlapSphere(controller.transform.position, config.InteractionRange);
            Collider[] interactables = nearbyColliders.Where(collider => collider.GetComponent<IInteractable>() != null).ToArray();

			IInteractable closestInteractable = interactables.OrderBy(collider => Vector3.Distance(controller.transform.position, collider.transform.position))
												.Select(collider => collider.GetComponent<IInteractable>())
												.FirstOrDefault();

            if (closestInteractable == null)
            {
				if (currentInteractable != null)
				{
					currentInteractable = null;
				}

				return;
            }

			if (closestInteractable != currentInteractable)
			{
				currentInteractable = closestInteractable;
			}
        }
	
		// METHODS
		public bool TryInteract()
		{
			return TryInteractWith(currentInteractable);
		}

		public bool TryInteractWith(IInteractable target)
		{
			if (target == null)
			{
				return false;
			}

			return target.Interact(controller);
		}
	}
}