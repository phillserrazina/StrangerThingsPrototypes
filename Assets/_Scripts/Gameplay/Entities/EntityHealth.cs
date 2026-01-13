using StrangerThings.Gameplay.Data;
using System;
using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
    public class EntityHealth
    {
        // VARIABLES
        public float MaxHealth => config.Health;
        public float CurrentHealth { get; private set; }

        private readonly EntityConfigSO config;
        private readonly EntityController controller;

        public event Action OnDeath;
        public event Action OnTakeDamage;

        // CONSTRUCTOR
        public EntityHealth(EntityController controller, EntityConfigSO config)
        {
            this.controller = controller;
            this.config = config;
            CurrentHealth = MaxHealth;
        }

        // METHODS
        public void TakeDamage(float damage)
        {
            if (config.TakeDamageEffect != null)
            {
                GameObject spawnedEffects = MonoBehaviour.Instantiate(config.TakeDamageEffect, controller.transform.position + Vector3.up * 1.3f, controller.transform.rotation);
                MonoBehaviour.Destroy(spawnedEffects, 2f);
            }

            CurrentHealth -= damage;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        
            if (CurrentHealth <= 0f)
            {
                OnDeath?.Invoke();
                return;
            }

            OnTakeDamage?.Invoke();
        }
    }
}