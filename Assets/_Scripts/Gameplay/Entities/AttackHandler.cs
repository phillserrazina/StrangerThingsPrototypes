using System;
using System.Collections.Generic;

using Lucerna.Managers;

namespace StrangerThings.Gameplay.Entities
{
    public class AttackHandler : IAttack
    {
        // VARIABLES
        public event Action<string> OnAttackStarted;
        public event Action OnAttackFinished;
        public event Action<IDamageable> OnDealtDamage;
        public event Action<EntityController> OnKilledEntity;

        private readonly List<ActionLock> attackLocks = new();

        public bool IsAttacking { get; private set; } = false;

        // METHODS
        public virtual void StartAttack(string attackName, IDamageable target)
        {
            if (attackLocks.Count > 0)
            {
                return;
            }

            IsAttacking = true;
            OnAttackStarted?.Invoke(attackName);
        }

        public void DealDamage(IDamageable target)
        {
            CameraManager.Instance.ShakeCamera(0.1f, 3f, 8f);
            target.TakeDamage(10f);

            OnDealtDamage?.Invoke(target);
            
            if (target is EntityController entity)
            {
                if (entity.IsDead)
                {
                    OnKilledEntity?.Invoke(entity);
                }
            }
        }

        public virtual void FinishAttack()
        {
            IsAttacking = false;
            OnAttackFinished?.Invoke();
        }

        public void AddAttackLock()
        {
            attackLocks.Add(new());
            
            if (IsAttacking)
            {
                FinishAttack();
            }
        }

        public void RemoveAttackLock()
        {
            attackLocks.RemoveAt(0);
        }
    }
}