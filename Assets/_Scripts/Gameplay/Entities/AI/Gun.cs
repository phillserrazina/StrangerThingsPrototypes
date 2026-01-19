using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class Gun : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Transform muzzlePoint;
		[SerializeField] private GameObject muzzleFlashEffect;
	
		// METHODS
		public void Shoot(EntityController shooter, IDamageable target)
		{
			GameObject spawnedFlash = Instantiate(muzzleFlashEffect, muzzlePoint.transform.position, muzzlePoint.transform.rotation);
			Destroy(spawnedFlash, 2f);

			float oddsOfHitting = 1f;

			if (target is PlayerController player)
			{
				if (player.IsSprinting)
				{
					oddsOfHitting = 0.1f;
				}
				else if (player.IsMoving)
				{
					oddsOfHitting = 0.5f;
				}
			}

            if (Random.value < oddsOfHitting)
            {
                shooter.DealDamage(target);
            }
        }
	}
}