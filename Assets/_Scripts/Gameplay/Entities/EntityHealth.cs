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

        public event Action OnDeath;
        public event Action OnTakeDamage;

        // CONSTRUCTOR
        public EntityHealth(EntityConfigSO config)
        {
            this.config = config;
            CurrentHealth = MaxHealth;
        }

        // METHODS
        public void TakeDamage(float damage)
        {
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