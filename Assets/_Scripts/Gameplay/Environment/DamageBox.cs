using UnityEngine;

namespace StrangerThings.Gameplay.Environment
{
	public class DamageBox : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private GameObject breakEffect;

        // EXECUTION FUNCTIONS
        private void OnCollisionEnter(Collision other)
        {
            if (other.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(10f);
                GameObject spawnedEffect = Instantiate(breakEffect, transform.position, Quaternion.identity);
                Destroy(spawnedEffect, 5f);

                Destroy(gameObject);
            }
        }

        // METHODS

        // CALLBACKS

        // HELPER CLASSES
    }
}