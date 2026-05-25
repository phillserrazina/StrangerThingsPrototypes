using System.Collections.Generic;

using UnityEngine;

using Lucerna.Managers;
using StrangerThings.Gameplay.Data;
using System;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerMovement : IMovement
    {
        // VARIABLES
        public float CurrentSpeed
        {
            get
            {
                if (movementLocks.Count > 0)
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

        private CameraManager cameraManager;

        private Vector3 currentInput;
        private Vector3 currentDirection;
        private readonly List<ActionLock> movementLocks = new();
        public int MovementLocksCount => movementLocks.Count;

        public bool IsSprinting { get; private set; } = false;
        public bool IsFlying { get; private set; } = false;

        public event Action OnBeganMoving;
        public event Action OnStoppedMoving;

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
            if (cameraManager == null)
            {
                cameraManager = CameraManager.Instance;
                
                if (cameraManager == null)
                {
                    return;
                }
            }

            Vector3 movementInput = cameraManager.CurrentActiveCamera.transform.forward * currentInput.z
                                    + cameraManager.CurrentActiveCamera.transform.right * currentInput.x;
            movementInput.y = 0f;

            if (movementLocks.Count > 0)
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

            if (IsFlying)
            {
                currentVerticalSpeed = config.FlightSpeed * deltaTime;
            }

            currentVerticalSpeed -= config.FallSpeed * deltaTime;
            velocity.y = currentVerticalSpeed;
            characterController.Move(velocity);
        }

        // METHODS
        public void ReceiveMovementInput(Vector3 input)
        {
            currentInput = input;

            if (movementLocks.Count > 0)
            {
                return;
            }

            if (input.magnitude > 0f)
            {
                OnBeganMoving?.Invoke();
            }
            else
            {
                OnStoppedMoving?.Invoke();
            }
        }

        public void SetSprintActive(bool isActive)
        {
            IsSprinting = isActive;
            
            if (movementLocks.Count == 0)
            {
                cameraManager.SetActiveCamera(isActive ? "Sprint Camera" : "Default Camera");
            }
        }

        public void SetFlightActive(bool isActive)
        {
            IsFlying = isActive;
        }

        public void Stop()
        {
            currentDirection = Vector3.zero;
            characterController.Move(Vector3.zero);

            cameraManager.SetActiveCamera("Default Camera");

            OnStoppedMoving?.Invoke();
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

        public void AddMovementLock()
        {
            movementLocks.Add(new());
            Stop();
        }

        public void RemoveMovementLock()
        {
            movementLocks.RemoveAt(0);
        }
    }
}