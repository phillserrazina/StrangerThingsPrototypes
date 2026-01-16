using System;

using UnityEngine;

using StrangerThings.Gameplay.Entities;

namespace StrangerThings.Gameplay.Systems
{
	public class PlayerManager : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private Transform spawnPoint;
		[SerializeField] private PlayerController playerPrefab;

		private PlayerController defaultController;
		private PlayerController currentController;

		public event Action<PlayerController> OnPlayerSpawned;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            PlayerController spawnedPlayer = FindFirstObjectByType<PlayerController>();

            if (spawnedPlayer == null)
            {
                spawnedPlayer = Instantiate(playerPrefab, transform);
                spawnedPlayer.TeleportTo(spawnPoint.position, spawnPoint.rotation);
            }

            OnPlayerSpawned?.Invoke(spawnedPlayer);
        }
    }
}