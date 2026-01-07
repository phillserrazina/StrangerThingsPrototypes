using DG.Tweening;
using Lucerna.Entities;
using StrangerThings.Gameplay.Entities;
using UnityEngine;

namespace StrangerThings.Gameplay.Environment
{
	public class Portal : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Transform enterPoint;
		[SerializeField] private Portal otherPortal;
	
		// EXECUTION FUNCTIONS
	
		// METHODS
		public void Enter(PlayerController entity)
		{
			entity.transform.DOMove(enterPoint.position, 0.2f);
			entity.transform.DORotate(enterPoint.eulerAngles, 0.2f);

			entity.Animator.Play("Portal Enter", 0.2f);

			DOVirtual.DelayedCall(1f, () =>
			{
				otherPortal.Exit(entity);
			});
		}

		public void Exit(PlayerController entity)
		{
			entity.TeleportTo(transform.position);
			entity.transform.eulerAngles = transform.eulerAngles;

			DOVirtual.DelayedCall(0.5f, () =>
			{
				entity.Animator.Play("Portal Exit", 0.2f);
			});
        }

        // CALLBACKS

        // HELPER CLASSES
    }
}