using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed => characterController.velocity.magnitude;
        private float currentVerticalSpeed = 0f;

        private readonly CharacterController characterController;

        private Vector3 currentInput;
        private Vector3 currentDirection;

        // CONSTRUCTOR
        public PlayerMovement(CharacterController characterController)
        {
            this.characterController = characterController;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            Vector3 movementInput = Camera.main.transform.forward * currentInput.z
                                    + Camera.main.transform.right * currentInput.x;
            movementInput.y = 0f;

            currentDirection = Vector3.Lerp(currentDirection, movementInput, 5 * deltaTime);

            if (movementInput.magnitude > 0f)
            {
                characterController.transform.forward = currentDirection;
            }

            Vector3 velocity = currentDirection * deltaTime * 2f;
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

        // CALLBACKS

        // HELPER CLASSES
    }
}