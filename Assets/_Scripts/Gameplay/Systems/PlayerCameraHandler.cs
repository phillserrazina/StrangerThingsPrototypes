using UnityEngine;

using Lucerna.Managers;

namespace StrangerThings.Gameplay.Systems
{
	public class PlayerCameraHandler : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private PlayerManager playerManager;
        private CameraManager cameraManager;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            playerManager.OnPlayerSpawned += PlayerManager_OnPlayerSpawned;
        }

        private void OnDestroy()
        {
            playerManager.OnPlayerSpawned -= PlayerManager_OnPlayerSpawned;
        }

        // CALLBACKS
        private void PlayerManager_OnPlayerSpawned(Entities.PlayerController spawnedPlayer)
        {
            if (cameraManager == null)
            {
                cameraManager = CameraManager.Instance;
            }

            cameraManager.SetFollow(spawnedPlayer.transform);
        }
    }
}