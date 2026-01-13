using Lucerna.Managers;

using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class EntityAnimationFunctions : MonoBehaviour 
	{
		// VARIABLES
		[SerializeField] private Collider hitBox;
        [SerializeField] private TrailRenderer leftTrail;
        [SerializeField] private TrailRenderer rightTrail;

        [Space(5)]
        [SerializeField] private Transform splatterPoint;
        [SerializeField] private GameObject splatterPrefab;

        private EntityController controller;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            controller = GetComponentInParent<EntityController>();
            hitBox.gameObject.SetActive(false);
        }

        // METHODS
        public void SetHitBoxActive(int value)
        {
            hitBox.gameObject.SetActive(value == 1);
        }

        public void SetLeftTrailActive(int value)
        {
            leftTrail.emitting = value == 1;
        }

        public void SetRightTrailActive(int value)
        {
            rightTrail.emitting = value == 1;
        }

        public void SpawnBlood()
        {
            CameraManager.Instance.ShakeCamera(0.1f, 1f, 2f);
            GameObject spawnedSplatter = Instantiate(splatterPrefab, splatterPoint.transform.position, Quaternion.Euler(new Vector3(-90f, 0f, 0f)));
            Destroy(spawnedSplatter, 2f);
        }

        public void EnableComboPress()
        {
            if (controller.Attack is PlayerAttack playerAttack)
            {
                playerAttack.EnableComboPress();
            }
        }

        public void ResetCombo()
        {
            if (controller.Attack is PlayerAttack playerAttack)
            {
                playerAttack.DisableComboPress();
                playerAttack.SetComboCounter(1);
            }
        }
    }
}