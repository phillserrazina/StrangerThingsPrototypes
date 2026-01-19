using System;

using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.Managers;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController
	{
        // VARIABLES
        [SerializeField] private CharacterController characterController;

        [Header("Debug")]
        private int MovementLocks => movement == null ? 0 : (movement as PlayerMovement).MovementLocksCount;
        private int AttackLocks => attack == null ? 0 : attack.AttackLockCount;

        private EntityEatingHandler eating;
        private EntityCurrencyHandler currency;
        private EntityInteractionHandler interactions;

        public bool IsMoving => movement.CurrentSpeed > 0f;
        public bool IsSprinting => movement.CurrentSpeed > 1.5f;

        public event Action<CurrencyChangeData> OnCurrencyChanged;

        // EXECUTION FUNCTIONS
        public override void OnAwake()
        {
            movement = new PlayerMovement(characterController, config, CameraManager.Instance);
            attack = new PlayerAttack();
            interactions = new EntityInteractionHandler(this, config);
            eating = new EntityEatingHandler(this, config);
            currency = new EntityCurrencyHandler();

            attack.OnAttackStarted += AttackHandler_OnAttackStarted;
            attack.OnAttackInterrupted += AttackHandler_OnAttackInterrupted;
            attack.OnAttackFinished += AttackHandler_OnAttackFinished;
            attack.OnKilledEntity += AttackHandler_OnKilledEntity;

            eating.OnBeganEating += EntityEatingHandler_OnBeganEating;
            eating.OnEntityEaten += EntityEatingHandler_OnEntityEaten;
            eating.OnFinishedEating += EntityEatingHandler_OnFinishedEating;

            currency.OnCurrencyChanged += EntityCurrencyHandler_OnCurrencyChanged;

            base.OnAwake();
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);
            animations.Update(Time.deltaTime);
            interactions.Update(Time.deltaTime);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            attack.OnAttackStarted -= AttackHandler_OnAttackStarted;
            attack.OnAttackFinished -= AttackHandler_OnAttackFinished;
            attack.OnKilledEntity -= AttackHandler_OnKilledEntity;

            eating.OnEntityEaten -= EntityEatingHandler_OnEntityEaten;

            currency.OnCurrencyChanged -= EntityCurrencyHandler_OnCurrencyChanged;
        }

        // METHODS
        public void OnMove(InputValue input)
        {
            Vector2 inputValue = input.Get<Vector2>();
            movement.ReceiveMovementInput(new Vector3(inputValue.x, 0f, inputValue.y));
        }

        public void OnSprint(InputValue input)
        {
            (movement as PlayerMovement).SetSprintActive(input.isPressed);
        }

        public void OnInteract(InputValue input)
        {
            if (input.isPressed)
            {
                interactions.TryInteract();
            }
        }

        public void OnLightAttack(InputValue input)
        {
            if (input.isPressed)
            {
                attack.StartAttack("Light Attack", null);
            }
        }

        public void OnHeavyAttack(InputValue input)
        {
            if (input.isPressed)
            {
                attack.StartAttack("Heavy Attack", null);
            }
        }

        public void TryToEat(EatableEntityHandler entity, Transform eatPoint, Transform lookAtPoint)
        {
            eating.Eat(entity, eatPoint, lookAtPoint);
        }

        public void TeleportTo(Vector3 point, Quaternion? rotation = null) => movement.TeleportTo(point, rotation);

        public void EnableComboPress()
        {
            (attack as PlayerAttack).EnableComboPress();
        }

        public void DisableComboPress()
        {
            (attack as PlayerAttack).DisableComboPress();
        }

        public void SetComboCounter(int value)
        {
            (attack as PlayerAttack).SetComboCounter(value);
        }

        // CALLBACKS
        private void AttackHandler_OnAttackStarted(string attackName) => movement.AddMovementLock();
        private void AttackHandler_OnAttackInterrupted() => movement.RemoveMovementLock();
        private void AttackHandler_OnAttackFinished() => movement.RemoveMovementLock();

        private void AttackHandler_OnKilledEntity(EntityController target)
        {
            currency.Add(CurrencyTypes.Blood, 50);
        }

        private void EntityEatingHandler_OnBeganEating(EatableEntityHandler target)
        {
            attack.AddAttackLock();
            movement.AddMovementLock();
        }

        private void EntityEatingHandler_OnEntityEaten(EatableEntityHandler target)
        {
            currency.Add(CurrencyTypes.Flesh, 100);
        }

        private void EntityEatingHandler_OnFinishedEating()
        {
            attack.RemoveAttackLock();
            movement.RemoveMovementLock();
        }

        private void EntityCurrencyHandler_OnCurrencyChanged(CurrencyChangeData changeData) => OnCurrencyChanged?.Invoke(changeData);
    }

    public struct ActionLock
    {

    }
}