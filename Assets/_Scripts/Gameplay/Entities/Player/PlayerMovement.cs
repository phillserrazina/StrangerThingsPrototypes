using UnityEngine;

using Lucerna.Managers;
using StrangerThings.Gameplay.Data;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed
        {
            get
            {
                if (!movementIsEnabled)
                {
                    return 0f;
                }

                if (currentInput.magnitude > 0f)
                {
                    return IsSprinting ? 2f : 1f;
                }

                return 0f;
            }
        }
        private float currentVerticalSpeed = 0f;

        private readonly EntityConfigSO config;
        private readonly CharacterController characterController;

        private readonly CameraManager cameraManager;

        private Vector3 currentInput;
        private Vector3 currentDirection;

        public bool IsSprinting { get; private set; } = false;

        private bool movementIsEnabled = true;

        // CONSTRUCTOR
        public PlayerMovement(CharacterController characterController, EntityConfigSO config, CameraManager cameraManager)
        {
            this.characterController = characterController;
            this.config = config;

            this.cameraManager = cameraManager;
        }

        // EXECUTION FUNCTIONS
        public void Update(float deltaTime)
        {
            Vector3 movementInput = cameraManager.CurrentActiveCamera.transform.forward * currentInput.z
                                    + cameraManager.CurrentActiveCamera.transform.right * currentInput.x;
            movementInput.y = 0f;

            if (!movementIsEnabled)
            {
                movementInput = Vector3.zero;
            }

            currentDirection = Vector3.MoveTowards(currentDirection, movementInput, config.MovementSmoothness * deltaTime);

            if (movementInput.magnitude > 0f)
            {
                characterController.transform.forward = currentDirection;
            }

            Vector3 velocity = (IsSprinting ? config.SprintSpeed : config.MovementSpeed) * deltaTime * currentDirection;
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

        public void SetSprintActive(bool isActive)
        {
            IsSprinting = isActive;
            cameraManager.SetActiveCamera(isActive ? "Sprint Camera" : "Default Camera");
        }

        public void Stop()
        {
            currentDirection = Vector3.zero;
            characterController.Move(Vector3.zero);
        }

        public void TeleportTo(Vector3 point, Quaternion? rotation = null)
        {
            characterController.enabled = false;
            characterController.transform.position = point;

            if (rotation.HasValue)
            {
                characterController.transform.rotation = rotation.Value;
            }

            characterController.enabled = true;
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementIsEnabled = enabled;

            if (!movementIsEnabled)
            {
                Stop();
            }
        }
    }
}