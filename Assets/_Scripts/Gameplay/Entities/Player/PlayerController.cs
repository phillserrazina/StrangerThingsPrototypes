using System;

using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.Managers;
using StrangerThings.Gameplay.Systems;
using DG.Tweening;
using Unity.Cinemachine;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerController : EntityController
	{
        // VARIABLES
        [SerializeField] private CharacterController characterController;

        private int MovementLocks => movement == null ? 0 : (movement as PlayerMovement).MovementLocksCount;
        private int AttackLocks => attack == null ? 0 : attack.AttackLockCount;

        private EntityEatingHandler eating;
        private EntityCurrencyHandler currency;
        private EntityInteractionHandler interactions;
        private PlayerScan scan;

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

            if (TryGet(out scan))
            {
                scan.OnScanStarted += PlayerScan_OnScanStarted;
                scan.OnScanComplete += PlayerScan_OnScanComplete;
            }

            animations = new PlayerAnimationHandler(Animator, health, movement, attack, config, scan);
        }

        private void Update()
        {
            movement.Update(Time.deltaTime);
            animations.Update(Time.deltaTime);
            interactions.Update(Time.deltaTime);

            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                FindFirstObjectByType<WorldSwapManager>().BeginWorldSwapping();
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            attack.OnAttackStarted -= AttackHandler_OnAttackStarted;
            attack.OnAttackFinished -= AttackHandler_OnAttackFinished;
            attack.OnKilledEntity -= AttackHandler_OnKilledEntity;

            eating.OnEntityEaten -= EntityEatingHandler_OnEntityEaten;

            currency.OnCurrencyChanged -= EntityCurrencyHandler_OnCurrencyChanged;

            if (scan != null)
            {
                scan.OnScanComplete -= PlayerScan_OnScanComplete;
            }
        }

        // METHODS
        public void Move(Vector3 input)
        {
            movement.ReceiveMovementInput(input);
        }

        public void OnSprint(bool isPressed)
        {
            (movement as PlayerMovement).SetSprintActive(isPressed);
        }

        public void OnInteract(bool isPressed)
        {
            if (isPressed)
            {
                interactions.TryInteract();
            }
        }

        public void OnScan()
        {
            scan.BeginScan();
        }

        public void OnLightAttack(bool isPressed)
        {
            if (isPressed)
            {
                attack.StartAttack("Light Attack", null);
            }
        }

        public void OnHeavyAttack(bool isPressed)
        {
            if (isPressed)
            {
                attack.StartAttack("Heavy Attack", null);
            }
        }

        public void OnJump(bool isPressed)
        {
            (movement as PlayerMovement).SetFlightActive(isPressed);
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

        public void BeginUpgrades(Transform targetTransform)
        {
            float transitionDuration = 0.5f;

            Animator.Play("Sit", transitionDuration);
            movement.AddMovementLock();
            attack.AddAttackLock();

            CameraManager.Instance.CurrentActiveCamera.GetComponent<CinemachineInputAxisController>().enabled = false;

            transform.DOMove(targetTransform.position, transitionDuration);
            transform.DORotate(targetTransform.eulerAngles, transitionDuration);
        }

        public void StopUpgrades()
        {
            float transitionDuration = 0.5f;

            CameraManager.Instance.CurrentActiveCamera.GetComponent<CinemachineInputAxisController>().enabled = true;

            Animator.Play("Locomotion", transitionDuration);
            movement.RemoveMovementLock();
            attack.RemoveAttackLock();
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

        private void PlayerScan_OnScanStarted()
        {
            attack.AddAttackLock();
            movement.AddMovementLock();
        }

        private void PlayerScan_OnScanComplete()
        {
            attack.RemoveAttackLock();
            movement.RemoveMovementLock();
        }
    }

    public struct ActionLock
    {

    }
}