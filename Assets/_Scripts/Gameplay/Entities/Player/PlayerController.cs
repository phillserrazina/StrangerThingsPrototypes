using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.Managers;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController
	{
        // VARIABLES
        [SerializeField] private CharacterController characterController;

        private EntityInteractionHandler interactions;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            Movement = new PlayerMovement(characterController, config);
            Attack = new PlayerAttack(this, Movement);
            interactions = new EntityInteractionHandler(this, config);

            base.OnAwake();
        }

        private void Update()
        {
            Movement.Update(Time.deltaTime);
            Animations.Update(Time.deltaTime);
            interactions.Update(Time.deltaTime);

            if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
            {
                CameraManager.Instance.SetActiveCamera("Sprint Camera");
                (Movement as PlayerMovement).IsSprinting = true;
            }
            else if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
            {
                CameraManager.Instance.SetActiveCamera("Default Camera");
                (Movement as PlayerMovement).IsSprinting = false;
            }
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            Movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void OnInteract(InputValue input)
        {
            if (input.isPressed)
            {
                interactions.TryInteract();
            }
        }

        public void OnLightAttack(InputValue input)
        {
            if (input.isPressed)
            {
                Attack.StartAttack("Light Attack", null);
            }
        }

        public void OnHeavyAttack(InputValue input)
        {
            if (input.isPressed)
            {
                Attack.StartAttack("Heavy Attack", null);
            }
        }

        public void TeleportTo(Vector3 point, Quaternion? rotation = null) => Movement.TeleportTo(point, rotation);
    }
}