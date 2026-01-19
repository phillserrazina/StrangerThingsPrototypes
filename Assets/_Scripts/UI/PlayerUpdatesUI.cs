using UnityEngine;
using TMPro;

using DG.Tweening;

using StrangerThings.Gameplay.Systems;
using StrangerThings.Gameplay.Entities;

namespace StrangerThings.UI
{
	public class PlayerUpdatesUI : MonoBehaviour 
	{
        // VARIABLES
        [SerializeField] private GameObject updatePrefab;
        [SerializeField] private Transform updateContents;

        private PlayerController player;
        private PlayerManager playerManager;

        // EXECUTION FUNCTIONS
        private void Awake()
        {
            playerManager = FindFirstObjectByType<PlayerManager>();
            playerManager.OnPlayerSpawned += PlayerManager_OnPlayerSpawned;

            GameObject spawnedUpdate = Instantiate(updatePrefab, updateContents);
            TMP_Text textComponent = spawnedUpdate.GetComponentInChildren<TMP_Text>();
            textComponent.text = "";
        }

        private void OnDestroy()
        {
            player.OnCurrencyChanged -= PlayerController_OnCurrencyChanged;
        }

        // METHODS
        public void SpawnUpdate(string updateMessage)
        {
            GameObject spawnedUpdate = Instantiate(updatePrefab, updateContents);
            TMP_Text textComponent = spawnedUpdate.GetComponentInChildren<TMP_Text>();
            
            Color color = textComponent.color;
            color.a = 0f;

            textComponent.color = color;
            textComponent.text = updateMessage;
            textComponent.transform.localPosition += Vector3.down * 50f;

            textComponent.transform.DOLocalMove(Vector3.zero, 0.5f);
            DOVirtual.Float(0f, 1f, 0.25f, result =>
            {
                color.a = Mathf.Lerp(0f, 1f, result);
                textComponent.color = color;
            });

            DOVirtual.DelayedCall(9f, () =>
            {
                RectTransform rectTransform = spawnedUpdate.GetComponent<RectTransform>();
                float initialValue = rectTransform.sizeDelta.y;

                DOVirtual.Float(1f, 0f, 0.25f, result =>
                {
                    color.a = Mathf.Lerp(0f, 1f, result);
                    textComponent.color = color;
                });

                DOVirtual.Float(initialValue, 0f, 0.5f, result =>
                {
                    rectTransform.sizeDelta = new(rectTransform.sizeDelta.x, result);
                })
                .OnComplete(() =>
                {
                    Destroy(spawnedUpdate);
                });
            });
        }

        // CALLBACKS
        private void PlayerManager_OnPlayerSpawned(PlayerController spawnedPlayer)
        {
            player = spawnedPlayer;
            spawnedPlayer.OnCurrencyChanged += PlayerController_OnCurrencyChanged;
            playerManager.OnPlayerSpawned -= PlayerManager_OnPlayerSpawned;
        }

        private void PlayerController_OnCurrencyChanged(CurrencyChangeData currencyChangeData)
        {
            string sign = currencyChangeData.Value < 0 ? "" : "+";
            string message = $"{sign}{currencyChangeData.Value} {currencyChangeData.Stat}";
            SpawnUpdate(message);
        }
    }
}