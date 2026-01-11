using UnityEngine;
using System;
using CashMachine.Data;

namespace CashMachine.Core
{
    public class SaveManager : MonoBehaviour
    {
        private const string SAVE_KEY = "CashMachine_SaveData";
        private const float AUTO_SAVE_INTERVAL = 30f;
        private const int MAX_OFFLINE_HOURS_FREE = 8;
        private const int MAX_OFFLINE_HOURS_UPGRADED = 24;

        public event Action<double> OnOfflineEarningsCalculated;
        public event Action OnGameLoaded;
        public event Action OnGameSaved;

        public SaveData CurrentSaveData { get; private set; }
        public double PendingOfflineEarnings { get; private set; }
        public float OfflineSeconds { get; private set; }

        private float _autoSaveTimer;
        private bool _hasOfflineCapacityUpgrade;

        private void Awake()
        {
            CurrentSaveData = new SaveData();
        }

        private void Update()
        {
            _autoSaveTimer += Time.deltaTime;
            if (_autoSaveTimer >= AUTO_SAVE_INTERVAL)
            {
                _autoSaveTimer = 0f;
                SaveGame();
            }
        }

        /// <summary>
        /// Saves the current game state
        /// </summary>
        public void SaveGame()
        {
            if (GameManager.Instance?.CurrencyManager == null) return;

            // Update save data from managers
            CurrentSaveData.mainCurrency = GameManager.Instance.CurrencyManager.MainCurrency;
            CurrentSaveData.gems = GameManager.Instance.CurrencyManager.Gems;
            CurrentSaveData.lastSaveTimestamp = SaveData.GetCurrentTimestamp();

            // Serialize and save
            string json = JsonUtility.ToJson(CurrentSaveData);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();

            OnGameSaved?.Invoke();
            Debug.Log("Game saved successfully.");
        }

        /// <summary>
        /// Loads the game state from storage
        /// </summary>
        public void LoadGame()
        {
            if (!PlayerPrefs.HasKey(SAVE_KEY))
            {
                Debug.Log("No save data found. Starting fresh game.");
                CurrentSaveData = new SaveData();
                OnGameLoaded?.Invoke();
                return;
            }

            try
            {
                string json = PlayerPrefs.GetString(SAVE_KEY);
                CurrentSaveData = JsonUtility.FromJson<SaveData>(json);

                // Apply loaded data to managers
                ApplyLoadedData();

                OnGameLoaded?.Invoke();
                Debug.Log("Game loaded successfully.");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load save data: {e.Message}");
                CurrentSaveData = new SaveData();
            }
        }

        /// <summary>
        /// Applies loaded save data to game managers
        /// </summary>
        private void ApplyLoadedData()
        {
            if (GameManager.Instance?.CurrencyManager == null) return;

            GameManager.Instance.CurrencyManager.SetCurrency(CurrentSaveData.mainCurrency);
            GameManager.Instance.CurrencyManager.SetGems(CurrentSaveData.gems);
        }

        /// <summary>
        /// Calculates earnings accumulated while offline
        /// </summary>
        public void CalculateOfflineEarnings()
        {
            long secondsAway = CurrentSaveData.GetSecondsSinceLastSave();

            if (secondsAway <= 0)
            {
                PendingOfflineEarnings = 0;
                OfflineSeconds = 0;
                return;
            }

            // Cap offline time
            int maxHours = _hasOfflineCapacityUpgrade ? MAX_OFFLINE_HOURS_UPGRADED : MAX_OFFLINE_HOURS_FREE;
            int maxSeconds = maxHours * 3600;
            secondsAway = Math.Min(secondsAway, maxSeconds);

            OfflineSeconds = secondsAway;

            // Calculate earnings based on production rate
            // This will be properly implemented when GeneratorManager/ProductionManager exist
            double productionPerSecond = GetTotalProductionPerSecond();
            double offlineMultiplier = GetOfflineMultiplier();

            PendingOfflineEarnings = productionPerSecond * secondsAway * offlineMultiplier;

            if (PendingOfflineEarnings > 0)
            {
                OnOfflineEarningsCalculated?.Invoke(PendingOfflineEarnings);
            }
        }

        /// <summary>
        /// Claims the pending offline earnings
        /// </summary>
        /// <param name="multiplier">Multiplier to apply (e.g., 2x for ad bonus)</param>
        public void ClaimOfflineEarnings(double multiplier = 1.0)
        {
            if (PendingOfflineEarnings <= 0) return;

            double earnings = PendingOfflineEarnings * multiplier;
            GameManager.Instance?.CurrencyManager?.Add(earnings);

            // Add to lifetime earnings
            CurrentSaveData.lifetimeEarnings += earnings;

            PendingOfflineEarnings = 0;
            OfflineSeconds = 0;
        }

        /// <summary>
        /// Gets total production per second (placeholder - will integrate with GeneratorManager)
        /// </summary>
        private double GetTotalProductionPerSecond()
        {
            // TODO: Integrate with GeneratorManager when implemented
            return 0;
        }

        /// <summary>
        /// Gets the offline earnings multiplier (from upgrades)
        /// </summary>
        private double GetOfflineMultiplier()
        {
            // Default offline earnings are 50% of normal production
            // Can be upgraded
            return 0.5;
        }

        /// <summary>
        /// Sets the offline capacity upgrade status
        /// </summary>
        public void SetOfflineCapacityUpgrade(bool hasUpgrade)
        {
            _hasOfflineCapacityUpgrade = hasUpgrade;
        }

        /// <summary>
        /// Deletes all save data (for testing or reset)
        /// </summary>
        public void DeleteSaveData()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
            CurrentSaveData = new SaveData();
            Debug.Log("Save data deleted.");
        }

        /// <summary>
        /// Updates generator data in save (called by GeneratorManager)
        /// </summary>
        public void UpdateGeneratorData(int[] counts, int[] levels)
        {
            if (counts != null) CurrentSaveData.generatorCounts = counts;
            if (levels != null) CurrentSaveData.generatorLevels = levels;
        }

        /// <summary>
        /// Updates prestige data in save
        /// </summary>
        public void UpdatePrestigeData(int count, double multiplier, double currency)
        {
            CurrentSaveData.prestigeCount = count;
            CurrentSaveData.prestigeMultiplier = multiplier;
            CurrentSaveData.prestigeCurrency = currency;
        }

        /// <summary>
        /// Adds to lifetime earnings tracker
        /// </summary>
        public void AddLifetimeEarnings(double amount)
        {
            CurrentSaveData.lifetimeEarnings += amount;
        }
    }
}
