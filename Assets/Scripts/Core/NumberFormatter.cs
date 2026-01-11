using System;

namespace CashMachine.Core
{
    public static class NumberFormatter
    {
        private static readonly string[] Suffixes =
        {
            "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc",
            "UDc", "DDc", "TDc", "QaDc", "QiDc", "SxDc", "SpDc", "OcDc", "NoDc", "Vg"
        };

        /// <summary>
        /// Formats a number with appropriate suffix (K, M, B, T, etc.)
        /// </summary>
        /// <param name="value">The number to format</param>
        /// <param name="decimalPlaces">Number of decimal places to show (default 2)</param>
        /// <returns>Formatted string with suffix</returns>
        public static string FormatNumber(double value, int decimalPlaces = 2)
        {
            // Handle edge cases
            if (double.IsNaN(value)) return "NaN";
            if (double.IsInfinity(value)) return "Infinity";
            if (value == 0) return "0";

            bool isNegative = value < 0;
            value = Math.Abs(value);

            if (value < 1000)
            {
                string result = value.ToString($"F{(value % 1 == 0 ? 0 : decimalPlaces)}");
                return isNegative ? "-" + result : result;
            }

            int suffixIndex = 0;
            while (value >= 1000 && suffixIndex < Suffixes.Length - 1)
            {
                value /= 1000;
                suffixIndex++;
            }

            string formatted = value.ToString($"F{decimalPlaces}");

            // Remove trailing zeros after decimal
            if (formatted.Contains("."))
            {
                formatted = formatted.TrimEnd('0').TrimEnd('.');
            }

            string finalResult = formatted + Suffixes[suffixIndex];
            return isNegative ? "-" + finalResult : finalResult;
        }

        /// <summary>
        /// Formats a currency value with dollar sign
        /// </summary>
        public static string FormatCurrency(double value, int decimalPlaces = 2)
        {
            return "$" + FormatNumber(value, decimalPlaces);
        }

        /// <summary>
        /// Formats time in seconds to "Xh Xm Xs" format
        /// </summary>
        /// <param name="seconds">Total seconds</param>
        /// <returns>Formatted time string</returns>
        public static string FormatTime(float seconds)
        {
            if (seconds < 0) return "0s";
            if (float.IsNaN(seconds) || float.IsInfinity(seconds)) return "Invalid";

            int totalSeconds = (int)seconds;

            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int secs = totalSeconds % 60;

            if (hours > 0)
            {
                return $"{hours}h {minutes}m {secs}s";
            }
            else if (minutes > 0)
            {
                return $"{minutes}m {secs}s";
            }
            else
            {
                return $"{secs}s";
            }
        }

        /// <summary>
        /// Formats time in seconds to compact format (e.g., "2:30" or "1:05:30")
        /// </summary>
        public static string FormatTimeCompact(float seconds)
        {
            if (seconds < 0) return "0:00";

            int totalSeconds = (int)seconds;
            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int secs = totalSeconds % 60;

            if (hours > 0)
            {
                return $"{hours}:{minutes:D2}:{secs:D2}";
            }
            else
            {
                return $"{minutes}:{secs:D2}";
            }
        }
    }
}
