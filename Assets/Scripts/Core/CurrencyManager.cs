using UnityEngine;
using System;

namespace CashMachine.Core
{
    public class CurrencyManager : MonoBehaviour
    {
        public event Action<double> OnCurrencyChanged;
        public event Action<long> OnGemsChanged;

        private double _mainCurrency;
        private long _gems;

        public double MainCurrency
        {
            get => _mainCurrency;
            private set
            {
                if (Math.Abs(_mainCurrency - value) > double.Epsilon)
                {
                    _mainCurrency = value;
                    OnCurrencyChanged?.Invoke(_mainCurrency);
                }
            }
        }

        public long Gems
        {
            get => _gems;
            private set
            {
                if (_gems != value)
                {
                    _gems = value;
                    OnGemsChanged?.Invoke(_gems);
                }
            }
        }

        /// <summary>
        /// Adds currency to the main balance
        /// </summary>
        /// <param name="amount">Amount to add (must be positive)</param>
        /// <returns>True if successful</returns>
        public bool Add(double amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("CurrencyManager.Add: Cannot add negative amount. Use Subtract instead.");
                return false;
            }

            MainCurrency += amount;
            return true;
        }

        /// <summary>
        /// Subtracts currency from the main balance
        /// </summary>
        /// <param name="amount">Amount to subtract (must be positive)</param>
        /// <returns>True if successful, false if insufficient funds</returns>
        public bool Subtract(double amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("CurrencyManager.Subtract: Cannot subtract negative amount. Use Add instead.");
                return false;
            }

            if (!CanAfford(amount))
            {
                return false;
            }

            MainCurrency -= amount;
            return true;
        }

        /// <summary>
        /// Checks if the player can afford a purchase
        /// </summary>
        /// <param name="amount">Cost to check</param>
        /// <returns>True if player has sufficient currency</returns>
        public bool CanAfford(double amount)
        {
            return MainCurrency >= amount;
        }

        /// <summary>
        /// Adds gems to the balance
        /// </summary>
        /// <param name="amount">Amount of gems to add</param>
        /// <returns>True if successful</returns>
        public bool AddGems(long amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("CurrencyManager.AddGems: Cannot add negative amount.");
                return false;
            }

            Gems += amount;
            return true;
        }

        /// <summary>
        /// Subtracts gems from the balance
        /// </summary>
        /// <param name="amount">Amount of gems to subtract</param>
        /// <returns>True if successful, false if insufficient gems</returns>
        public bool SubtractGems(long amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("CurrencyManager.SubtractGems: Cannot subtract negative amount.");
                return false;
            }

            if (!CanAffordGems(amount))
            {
                return false;
            }

            Gems -= amount;
            return true;
        }

        /// <summary>
        /// Checks if the player can afford a gem purchase
        /// </summary>
        /// <param name="amount">Gem cost to check</param>
        /// <returns>True if player has sufficient gems</returns>
        public bool CanAffordGems(long amount)
        {
            return Gems >= amount;
        }

        /// <summary>
        /// Sets the currency directly (used for loading save data)
        /// </summary>
        public void SetCurrency(double amount)
        {
            MainCurrency = Math.Max(0, amount);
        }

        /// <summary>
        /// Sets gems directly (used for loading save data)
        /// </summary>
        public void SetGems(long amount)
        {
            Gems = Math.Max(0, amount);
        }

        /// <summary>
        /// Resets currency to zero (used for prestige)
        /// </summary>
        public void ResetCurrency()
        {
            MainCurrency = 0;
        }

        /// <summary>
        /// Gets formatted currency string
        /// </summary>
        public string GetFormattedCurrency()
        {
            return NumberFormatter.FormatCurrency(MainCurrency);
        }

        /// <summary>
        /// Gets formatted gems string
        /// </summary>
        public string GetFormattedGems()
        {
            return NumberFormatter.FormatNumber(Gems, 0);
        }
    }
}
