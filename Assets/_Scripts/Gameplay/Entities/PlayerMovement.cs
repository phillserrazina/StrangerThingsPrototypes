using UnityEngine;

using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed => currentInput.magnitude;
        private float currentVerticalSpeed = 0f;

        private readonly EntityConfigSO config;
        private readonly CharacterController characterController;

        private Vector3 currentInput;
        private Vector3 currentDirection;

        // CONSTRUCTOR
        public PlayerMovement(CharacterController characterController, EntityConfigSO config)
        {
            this.characterController = characterController;
            this.config = config;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            Vector3 movementInput = Camera.main.transform.forward * currentInput.z
                                    + Camera.main.transform.right * currentInput.x;
            movementInput.y = 0f;

            currentDirection = Vector3.MoveTowards(currentDirection, movementInput, config.MovementSmoothness * deltaTime);

            if (movementInput.magnitude > 0f)
            {
                characterController.transform.forward = currentDirection;
            }

            Vector3 velocity = config.MovementSpeed * deltaTime * currentDirection;
            if (characterController.isGrounded)
            {
                currentVerticalSpeed = 0;
            }

            currentVerticalSpeed += Physics.gravity.y * deltaTime;
            velocity.y = currentVerticalSpeed;
            characterController.Move(velocity);
        }

        // METHODS
        public void ReceiveMovementInput(Vector3 input)
        {
            currentInput = input;
        }

        public void Stop()
        {
            characterController.Move(Vector3.zero);
        }

        public void TeleportTo(Vector3 point)
        {
            characterController.enabled = false;
            characterController.transform.position = point;
            characterController.enabled = true;
        }

        // CALLBACKS

        // HELPER CLASSES
    }
}