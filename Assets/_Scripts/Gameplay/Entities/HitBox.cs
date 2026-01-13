using UnityEngine;

using Lucerna.Entities;

namespace StrangerThings.Gameplay.Entities
{
	public class HitBox : GenericEntityComponent<EntityController> 
	{
        // EXECUTION FUNCTIONS
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IDamageable damageable) && (Object)damageable != Controller)
            {
                Controller.Attack.DealDamage(damageable);
            }
        }
    }
}