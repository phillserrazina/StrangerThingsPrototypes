using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;

using StrangerThings.Gameplay.Entities;

namespace StrangerThings.UI
{
	public class PlayerStatsUI : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private Image healthBarImage;
        [SerializeField] private float animationDuration = 0.2f;

        private EntityHealth playerHealth;
        private Tween currentUpdateTween;
        private float currentTargetAmount = 0f;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            playerHealth = FindFirstObjectByType<PlayerController>().Health;

            playerHealth.OnTakeDamage += EntityHealth_OnTakeDamage;
            playerHealth.OnDeath += EntityHealth_OnDeath;
        }

        private void OnDestroy()
        {
            playerHealth.OnTakeDamage -= EntityHealth_OnTakeDamage;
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
        private void EntityHealth_OnTakeDamage()
        {
            UpdateBar(playerHealth.CurrentHealth / playerHealth.MaxHealth);
        }

        private void EntityHealth_OnDeath()
        {
            UpdateBar(0f);
        }
    }
}