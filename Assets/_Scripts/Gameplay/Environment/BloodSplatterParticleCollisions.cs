using System.Collections.Generic;
using UnityEngine;

namespace StrangerThings.Gameplay.Environment
{
	public class BloodSplatterParticleCollisions : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private GameObject splatterPrefab;

        public ParticleSystem part;
        public List<ParticleCollisionEvent> collisionEvents;

        // EXECUTION FUNCTIONS
        void Start()
        {
            part = GetComponent<ParticleSystem>();
            collisionEvents = new List<ParticleCollisionEvent>();
        }

        private void OnParticleCollision(GameObject other)
        {
            int numCollisionEvents = part.GetCollisionEvents(other, collisionEvents);

            int i = 0;

            while (i < numCollisionEvents)
            {
                Vector3 pos = collisionEvents[i].intersection;
                var spawnedEffect = Instantiate(splatterPrefab, pos + Vector3.up * 0.2f, Quaternion.Euler(new Vector3(Random.Range(70f, 110f), 0f, Random.Range(0f, 360f))));

                spawnedEffect.transform.localScale *= Random.Range(0.5f, 1.1f);
                i++;
            }

        }

        // METHODS

        // CALLBACKS

        // HELPER CLASSES
    }
}