using Lucerna.Entities;

using StrangerThings.Gameplay.Data;
using System;

namespace StrangerThings.Gameplay.Entities
{
    public class PlayerAnimationHandler : AnimationHandler
    {
        // VARIABLES
        private readonly PlayerScan scan;

        // CONSTRUCTOR
        public PlayerAnimationHandler(EntityAnimationLibrary animator,
                                        EntityHealth health,
                                        IMovement movement,
                                        AttackHandler attack,
                                        EntityConfigSO config,
                                        PlayerScan scan)
            : base(animator, health, movement, attack, config)
        {
            if (scan != null)
            {
                this.scan = scan;
                scan.OnScanStarted += PlayerScan_OnScanStarted;
            }
        }

        // METHODS
        public override void Dispose()
        {
            base.Dispose();

            if (scan != null)
            {
                scan.OnScanStarted -= PlayerScan_OnScanStarted;
            }
        }

        // CALLBACKS
        private void PlayerScan_OnScanStarted()
        {
            animator.Play("Roar", 0.2f);
        }
    }
}