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
        
        private IMovement movement;
        private AnimationHandler animations;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            base.OnAwake();

            movement = new PlayerMovement(characterController, config);
            animations = new AnimationHandler(Animator, movement, config);
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);
            animations.Update(Time.deltaTime);
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }
    }
}