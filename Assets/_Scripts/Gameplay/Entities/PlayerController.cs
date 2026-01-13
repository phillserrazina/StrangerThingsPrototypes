using UnityEngine;
using UnityEngine.InputSystem;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController
	{
        // VARIABLES
        [SerializeField] private CharacterController characterController;
        [SerializeField] private EatableEntityHandler entity;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new PlayerMovement(characterController, config);
            Attack = new PlayerAttack(Movement);
         
            base.OnAwake();
        }

        private void Update()
        {
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                entity.RequestToGetEatenBy(this);
            }
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            Movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void OnLightAttack(InputValue input)
        {
            if (input.isPressed)
            {
                Attack.StartAttack("Light Attack");
            }
        }

        public void OnHeavyAttack(InputValue input)
        {
            if (input.isPressed)
            {
                Attack.StartAttack("Heavy Attack");
            }
        }

        public void TeleportTo(Vector3 point) => Movement.TeleportTo(point);
    }
}