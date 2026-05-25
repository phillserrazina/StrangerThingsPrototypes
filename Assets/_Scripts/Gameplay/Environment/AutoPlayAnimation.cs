using UnityEngine;

namespace StrangerThings.Gameplay.Environment
{
	public class AutoPlayAnimation : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Animator animator;
		[SerializeField] private string animationName;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            animator.Play(animationName);
        }
    }
}