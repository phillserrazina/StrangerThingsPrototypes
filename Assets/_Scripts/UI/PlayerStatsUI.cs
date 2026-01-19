using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;

using StrangerThings.Gameplay.Entities;
using StrangerThings.Gameplay.Systems;

namespace StrangerThings.UI
{
	public class PlayerStatsUI : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private Image healthBarImage;
        [SerializeField] private float animationDuration = 0.2f;

        private PlayerManager playerManager;
        private EntityController controller;
        private Tween currentUpdateTween;
        private float currentTargetAmount = 0f;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            playerManager = FindFirstObjectByType<PlayerManager>();
            playerManager.OnPlayerSpawned += PlayerManager_OnPlayerSpawned;
        }

        private void OnDestroy()
        {
            controller.OnTakeDamage -= EntityHealth_OnTakeDamage;
            controller.OnDeath -= EntityHealth_OnDeath;
        }

        // METHODS
        private void UpdateBar(float amount)
        {
            currentUpdateTween?.Kill();

            float initialAmount = healthBarImage.fillAmount;
            currentTargetAmount = amount;

            currentUpdateTween = DOVirtual.Float(initialAmount, currentTargetAmount, animationDuration, result =>
            {
                healthBarImage.fillAmount = result;
            });
        }

        // CALLBACKS
        private void PlayerManager_OnPlayerSpawned(PlayerController player)
        {
            controller = player;
            controller.OnTakeDamage += EntityHealth_OnTakeDamage;
            controller.OnDeath += EntityHealth_OnDeath;

            playerManager.OnPlayerSpawned -= PlayerManager_OnPlayerSpawned;
        }

        private void EntityHealth_OnTakeDamage()
        {
            UpdateBar(controller.CurrentHealthPercentage);
        }

        private void EntityHealth_OnDeath()
        {
            UpdateBar(0f);
        }
    }
}