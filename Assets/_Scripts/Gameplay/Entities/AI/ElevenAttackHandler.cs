using System.Linq;
using System.Collections.Generic;

using UnityEngine;

using DG.Tweening;

using StrangerThings.Gameplay.Environment;

namespace StrangerThings.Gameplay.Entities
{
    public class ElevenAttackHandler : AttackHandler
    {
        // VARIABLES
        private readonly EntityController controller;
        private readonly List<DamageBox> projectileList;

        // EXECUTION FUNCTIONS
        public ElevenAttackHandler(EntityController controller)
        {
            this.controller = controller;
            projectileList = new(MonoBehaviour.FindObjectsByType<DamageBox>(FindObjectsSortMode.None));
        }

        // METHODS
        public override void StartAttack(string attackName, IDamageable target)
        {
            if (IsAttacking)
            {
                return;
            }

            if (projectileList.Count == 0)
            {
                return;
            }

            DamageBox projectile = GetNextProjectile();
            projectileList.RemoveAt(0);

            projectile.transform.DOMove(projectile.transform.position + Vector3.up, 1f).OnComplete(() =>
            {
                MonoBehaviour targetObj = target as MonoBehaviour;
                Vector3 targetPoint = targetObj.transform.position + Vector3.up * 7f;
                Vector3 direction = targetPoint - projectile.transform.position;
                projectile.GetComponent<Rigidbody>().AddForce(direction * 2f, ForceMode.Impulse);
            });

            base.StartAttack(attackName, target);
        }

        private DamageBox GetNextProjectile()
        {
            if (projectileList.Count == 0)
            {
                return null;
            }

            DamageBox closest = projectileList.OrderBy(projectile => 
                                                Vector3.Distance(projectile.transform.position, controller.transform.position))
                                                .FirstOrDefault();

            return closest;
        }
    }
}