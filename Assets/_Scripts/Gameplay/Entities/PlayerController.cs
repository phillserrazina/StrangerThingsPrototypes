using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.Entities;

using StrangerThings.Gameplay.Data;
using StrangerThings.Gameplay.Environment;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController 
	{
        // VARIABLES
        [SerializeField] private EntityConfigSO config;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Portal portal;
        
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

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                portal.Enter(this);
            }
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void TeleportTo(Vector3 point) => movement.TeleportTo(point);
    }
}