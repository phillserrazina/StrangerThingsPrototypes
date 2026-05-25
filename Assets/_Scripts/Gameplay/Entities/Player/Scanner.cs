using System;

using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class Scanner : MonoBehaviour 
	{
        // VARIABLES
        public event Action<AIController> OnTargetScanned;

        // EXECUTION FUNCTIONS
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out AIController aiController))
            {
                OnTargetScanned?.Invoke(aiController);
            }
        }
    }
}