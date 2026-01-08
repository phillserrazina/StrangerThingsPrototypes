using UnityEngine;
using UnityEngine.InputSystem;

using StrangerThings.Gameplay.Environment;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController 
	{
        // VARIABLES
        [SerializeField] private CharacterController characterController;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new PlayerMovement(characterController, config);
            Attack = new AttackHandler(Movement);
         
            base.OnAwake();
        }

        private void Update()
        {
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            Movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void OnAttack(InputValue input)
        {
            if (input.isPressed)
            {
                Attack.StartAttack();
            }
        }

        public void TeleportTo(Vector3 point) => Movement.TeleportTo(point);
    }
}