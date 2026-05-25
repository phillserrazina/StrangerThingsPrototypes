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
        public float FlightSpeed = 5f;
        public float FallSpeed = 9.8f;

        [Header("Attack")]
        public float AttackRange = 10f;
        public float AttackCooldown = 1f;

        [Header("Interactions")]
        public float InteractionRange = 1f;
        public float EatingDestroyDelay = 4f;

        [Header("Animations")]
        public float BlendSpeed = 10f;
    }
}