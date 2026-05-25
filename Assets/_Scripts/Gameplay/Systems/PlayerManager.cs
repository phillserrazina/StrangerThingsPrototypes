using System;

using UnityEngine;
using UnityEngine.InputSystem;

using StrangerThings.Gameplay.Entities;

namespace StrangerThings.Gameplay.Systems
{
	public class PlayerManager : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private Transform spawnPoint;

        [Header("Characters")]
		[SerializeField] private PlayerController demogorgonController;
		[SerializeField] private PlayerController demopupController;
		[SerializeField] private PlayerController demodogController;
		[SerializeField] private PlayerController demobatController;

        private PlayerController defaultController;
		private PlayerController currentController;

		public event Action<PlayerController> OnPlayerSpawned;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            PlayerController spawnedPlayer = FindFirstObjectByType<PlayerController>();

            if (spawnedPlayer == null)
            {
                spawnedPlayer = demogorgonController;
                spawnedPlayer.gameObject.SetActive(true);
                spawnedPlayer.TeleportTo(spawnPoint.position, spawnPoint.rotation);
            }

            defaultController = spawnedPlayer;
            currentController = spawnedPlayer;

            OnPlayerSpawned?.Invoke(spawnedPlayer);
        }

        private void Update()
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                ChangeCharacter(demogorgonController);
            }
            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                ChangeCharacter(demopupController);
            }
            else if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                ChangeCharacter(demodogController);
            }
            else if (Keyboard.current.digit4Key.wasPressedThisFrame)
            {
                ChangeCharacter(demobatController);
            }
        }

        // METHODS
        private void ChangeCharacter(PlayerController newCharacter)
        {
            if (currentController != null)
            {
                currentController.gameObject.SetActive(false);
            }

            newCharacter.gameObject.SetActive(true);
            newCharacter.TeleportTo(currentController.transform.position, currentController.transform.rotation);
            currentController = newCharacter;

            OnPlayerSpawned?.Invoke(currentController);
        }

        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            currentController.Move(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void OnSprint(InputValue input)
        {
            currentController.OnSprint(input.isPressed);
        }

        public void OnInteract(InputValue input)
        {
            currentController.OnInteract(input.isPressed);
        }

        public void OnScan(InputValue input)
        {
            currentController.OnScan();
        }

        public void OnLightAttack(InputValue input)
        {
            currentController.OnLightAttack(input.isPressed);
        }

        public void OnHeavyAttack(InputValue input)
        {
            currentController.OnHeavyAttack(input.isPressed);
        }

        public void OnJump(InputValue input)
        {
            currentController.OnJump(input.isPressed);
        }
    }
}