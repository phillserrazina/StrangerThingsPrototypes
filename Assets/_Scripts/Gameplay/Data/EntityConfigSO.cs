using UnityEngine;

namespace StrangerThings.Gameplay.Data
{
	[CreateAssetMenu(menuName = "Stranger Things/Entity Config", fileName = "[Entity Config]")]
	public class EntityConfigSO : ScriptableObject 
	{
        // VARIABLES
        [Header("Health")]
        public float Health = 5f;
        public GameObject TakeDamageEffect;
        public GameObject GetEatenEffect;

        [Header("Movement")]
        public float MovementSpeed = 2.5f;
        public float SprintSpeed = 6f;
        public float MovementSmoothness = 5f;

        [Header("Animations")]
        public float BlendSpeed = 10f;

        // EXECUTION FUNCTIONS

        // METHODS

        // CALLBACKS

        // HELPER CLASSES
    }
}