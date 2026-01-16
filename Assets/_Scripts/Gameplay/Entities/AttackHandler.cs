using System;

using Lucerna.Managers;

namespace StrangerThings.Gameplay.Entities
{
    public class AttackHandler : IAttack
    {
        // VARIABLES
        protected readonly EntityController controller;
        private readonly IMovement movement;

        public event Action<string> OnAttackStarted;
        public event Action OnAttackFinished;

        public bool IsAttacking { get; private set; } = false;

        // CONSTRUCTOR
        public AttackHandler(EntityController controller, IMovement movement)
        {
            this.controller = controller;
            this.movement = movement;
        }

        // METHODS
        public virtual void StartAttack(string attackName, IDamageable target)
        {
            IsAttacking = true;

            movement.SetMovementEnabled(false);
            OnAttackStarted?.Invoke(attackName);
        }

        public void DealDamage(IDamageable target)
        {
            CameraManager.Instance.ShakeCamera(0.1f, 3f, 8f);
            target.TakeDamage(10f);
        }

        public virtual void FinishAttack()
        {
            IsAttacking = false;
            
            movement.SetMovementEnabled(true);
            OnAttackFinished?.Invoke();
        }
    }
}