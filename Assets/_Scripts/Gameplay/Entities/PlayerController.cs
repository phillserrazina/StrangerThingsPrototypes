using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.Entities;
using StrangerThings.Data;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController 
	{
        // VARIABLES
        [SerializeField] private EntityConfigSO config;
        [SerializeField] private CharacterController characterController;
        
        private PlayerMovement movement;
        private float animationValue = 0f;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            movement = new PlayerMovement(characterController, config);
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);

            animationValue = Mathf.MoveTowards(animationValue, movement.CurrentSpeed, config.BlendSpeed * Time.deltaTime);
            Animator.UpdateAnimator("Speed", animationValue);
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        // CALLBACKS

        // HELPER CLASSES
    }
}