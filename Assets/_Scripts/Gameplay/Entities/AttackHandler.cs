using System;

namespace StrangerThings.Gameplay.Entities
{
    public class AttackHandler : IAttack
    {
        // VARIABLES
        private readonly IMovement movement;

        public event Action OnAttackStarted;
        public event Action OnAttackFinished;

        public bool IsAttacking { get; private set; } = false;

        // CONSTRUCTOR
        public AttackHandler(IMovement movement)
        {
            this.movement = movement;
        }

        // METHODS
        public void StartAttack()
        {
            if (IsAttacking)
            {
                return;
            }

            IsAttacking = true;

            movement.SetMovementEnabled(false);
            OnAttackStarted?.Invoke();
        }

        public void DealDamage(IDamageable target)
        {
            target.TakeDamage(10f);
        }

        public void FinishAttack()
        {
            IsAttacking = false;
            
            movement.SetMovementEnabled(true);
            OnAttackFinished?.Invoke();
        }
    }
}