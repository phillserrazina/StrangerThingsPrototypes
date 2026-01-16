using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerAttack : AttackHandler
    {
        // VARIABLES
        private int currentComboCounter = 1;

        private bool comboIsAllowed = false;

        // CONSTRUCTOR
        public PlayerAttack(IMovement movement) : base(movement)
        {
        }

        // METHODS
        public override void StartAttack(string attackName)
        {
            if (comboIsAllowed)
            {
                currentComboCounter++;
                DisableComboPress();
            }
            else if (IsAttacking)
            {
                return;
            }

            attackName = $"{attackName} {currentComboCounter}";

            base.StartAttack(attackName);
        }

        public void EnableComboPress()
        {
            comboIsAllowed = true;
        }

        public void DisableComboPress()
        {
            comboIsAllowed = false;
        }

        public void SetComboCounter(int comboCounter) => currentComboCounter = comboCounter;

        // CALLBACKS

        // HELPER CLASSES
    }
}