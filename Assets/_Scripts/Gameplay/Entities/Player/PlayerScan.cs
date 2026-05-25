using System;
using System.Collections;

using UnityEngine;

using Lucerna.Entities;
using Lucerna.Managers;

namespace StrangerThings.Gameplay.Entities
{
	public class PlayerScan : GenericEntityComponent<PlayerController>
	{
        // VARIABLES
        [SerializeField] private Scanner scanner;
        [SerializeField] private ScanPing scanPingPrefab;

        [Header("Settings")]
        [SerializeField] private float pingDuration = 3f;

        [Header("Debug")]
        [SerializeField] private bool hasDamageUpgrade = true;

        private EntityAnimationLibrary animator;

        public event Action OnScanStarted;
		public event Action OnScanComplete;

        public bool IsScanning { get; private set; } = false;

        // EXECUTION FUNCTIONS
        public override void OnStart()
        {
            base.OnStart();

            animator = Controller.Animator;

            scanner.gameObject.SetActive(false);
            scanner.OnTargetScanned += Scanner_OnTargetScanned;
        }

        private void OnDestroy()
        {
            scanner.OnTargetScanned -= Scanner_OnTargetScanned;
        }

        // METHODS
        public void BeginScan()
        {
            if (IsScanning)
            {
                return;
            }

            animator.StartCoroutine(ScanCoroutine());
            OnScanStarted?.Invoke();
        }

        private IEnumerator ScanCoroutine()
        {
            IsScanning = true;

            yield return new WaitForSeconds(1f);

            scanner.transform.position = animator.transform.position;
            scanner.transform.localScale = Vector3.one;
            scanner.gameObject.SetActive(true);

            float currentScaleMultiplier = 0f;

            float shakeDuration = 0f;
            while (animator.IsPlaying("Roar"))
            {
                shakeDuration += Time.deltaTime;

                if (shakeDuration < 1f)
                {
                    CameraManager.Instance.ShakeCamera(0.1f, 5f);
                    currentScaleMultiplier += Time.deltaTime * 50f;
                    scanner.transform.localScale = Vector3.one * currentScaleMultiplier;
                }
                else
                {
                    scanner.gameObject.SetActive(false);
                }

                yield return null;
            }

            scanner.gameObject.SetActive(false);
            IsScanning = false;
            OnScanComplete?.Invoke();
        }

        // CALLBACK
        private void Scanner_OnTargetScanned(AIController scannedAi)
        {
            var spawnedPing = Instantiate(scanPingPrefab, scannedAi.transform);
            spawnedPing.transform.localPosition = Vector3.up * 2f;

            Destroy(spawnedPing.gameObject, pingDuration);

            if (hasDamageUpgrade)
            {
                scannedAi.TakeDamage(1f);
            }
        }
    }
}