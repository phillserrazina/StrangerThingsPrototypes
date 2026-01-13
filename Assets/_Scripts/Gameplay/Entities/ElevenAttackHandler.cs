using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
    public class ElevenAttackHandler : AttackHandler
    {
        // VARIABLES
        private readonly List<GameObject> projectileList;

        // EXECUTION FUNCTIONS
        public ElevenAttackHandler(IMovement movement, GameObject[] projectileList) : base(movement)
        {
            this.projectileList = new(projectileList);
        }

        // METHODS
        public override void StartAttack(string attackName)
        {
            if (IsAttacking)
            {
                return;
            }

            if (projectileList.Count == 0)
            {
                return;
            }

            PlayerController player = MonoBehaviour.FindFirstObjectByType<PlayerController>();
            GameObject projectile = projectileList[0];
            projectileList.RemoveAt(0);

            projectile.transform.DOMove(projectile.transform.position + Vector3.up, 1f).OnComplete(() =>
            {
                Vector3 direction = (player.transform.position + Vector3.up * 7f) - projectile.transform.position;
                projectile.GetComponent<Rigidbody>().AddForce(direction * 2f, ForceMode.Impulse);
            });

            base.StartAttack(attackName);
        }

        // CALLBACKS

        // HELPER CLASSES
    }
}