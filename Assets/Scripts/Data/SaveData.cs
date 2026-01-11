using System;

namespace CashMachine.Data
{
    [Serializable]
    public class SaveData
    {
        public double mainCurrency;
        public long gems;
        public int[] generatorCounts;
        public int[] generatorLevels;
        public double lifetimeEarnings;
        public int prestigeCount;
        public double prestigeMultiplier;
        public long lastSaveTimestamp;

        // Upgrade levels
        public int[] upgradeLevels;

        // Prestige upgrades
        public int[] prestigeUpgradeLevels;
        public double prestigeCurrency;

        // Settings
        public float musicVolume;
        public float sfxVolume;
        public bool musicMuted;
        public bool sfxMuted;

        public SaveData()
        {
            // Initialize with default values
            mainCurrency = 0;
            gems = 0;
            generatorCounts = new int[10]; // 10 generator types
            generatorLevels = new int[10];
            lifetimeEarnings = 0;
            prestigeCount = 0;
            prestigeMultiplier = 1.0;
            lastSaveTimestamp = GetCurrentTimestamp();
            upgradeLevels = new int[10];
            prestigeUpgradeLevels = new int[10];
            prestigeCurrency = 0;
            musicVolume = 1f;
            sfxVolume = 1f;
            musicMuted = false;
            sfxMuted = false;
        }

        public static long GetCurrentTimestamp()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public long GetSecondsSinceLastSave()
        {
            return GetCurrentTimestamp() - lastSaveTimestamp;
        }
    }
}
