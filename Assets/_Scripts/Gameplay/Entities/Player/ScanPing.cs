using UnityEngine;

namespace StrangerThings.Gameplay.Entities
{
	public class ScanPing : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private float rotationSpeed = 90f;
        [SerializeField] private float bobAmplitude = 1f;
        [SerializeField] private float bobFrequency = 1f;

        private float currentBobT = 0f;
        private Vector3 originalLocalPos;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            originalLocalPos = transform.localPosition;
        }

        private void Update()
        {
            currentBobT += Time.deltaTime * bobFrequency;
            transform.Rotate(rotationSpeed * Time.deltaTime * Vector3.up);
            transform.localPosition = originalLocalPos + Vector3.up * Mathf.PingPong(currentBobT, bobAmplitude);
        }
    }
}