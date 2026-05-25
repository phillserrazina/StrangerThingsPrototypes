using UnityEngine;
using UnityEngine.InputSystem;

using Lucerna.UI;
using DG.Tweening;

using StrangerThings.Gameplay.Entities;

namespace StrangerThings.Gameplay.Environment
{
	public class UpgradesArea : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private CanvasGroupFader debugCanvas;
        [SerializeField] private CanvasGroupFader testCanvas;

        private PlayerController player;

        // EXECUTION FUNCTIONS
        private void Update()
        {
            if (player != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                player.BeginUpgrades(transform);
                debugCanvas.FadeOut(0.25f);

                player = null;

                DOVirtual.DelayedCall(0.5f, () =>
                {
                    testCanvas.FadeIn(0.5f);
                });
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerController player))
            {
                debugCanvas.FadeIn(0.25f);
                this.player = player;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerController player))
            {
                debugCanvas.FadeOut(0.25f);
                this.player = null;
            }
        }

        // METHODS
        public void DebugExit()
        {
            player = FindFirstObjectByType<PlayerController>();
            player.StopUpgrades();

            testCanvas.FadeOut(0.5f);
            debugCanvas.FadeIn(0.25f);
        }

        // CALLBACKS

        // HELPER CLASSES
    }
}