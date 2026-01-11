using UnityEngine;
using System;

namespace CashMachine.Core
{
    public class TapController : MonoBehaviour
    {
        [Header("Tap Settings")]
        [SerializeField] private double _baseTapValue = 1.0;
        [SerializeField] private RectTransform _tapArea;

        [Header("Visual Feedback")]
        [SerializeField] private GameObject _floatingNumberPrefab;
        [SerializeField] private Transform _floatingNumberParent;

        public event Action<double, Vector2> OnTap;
        public event Action<int> OnTapStreakChanged;

        public double BaseTapValue
        {
            get => _baseTapValue;
            set => _baseTapValue = value;
        }

        private double _tapUpgradeMultiplier = 1.0;
        private double _prestigeMultiplier = 1.0;
        private int _tapStreak;
        private float _lastTapTime;
        private const float STREAK_TIMEOUT = 1.0f;

        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void Update()
        {
            // Reset streak if timed out
            if (_tapStreak > 0 && Time.time - _lastTapTime > STREAK_TIMEOUT)
            {
                _tapStreak = 0;
                OnTapStreakChanged?.Invoke(_tapStreak);
            }

            // Handle input
            if (Input.GetMouseButtonDown(0))
            {
                HandleTap(Input.mousePosition);
            }

            // Handle touch input
            if (Input.touchCount > 0)
            {
                foreach (Touch touch in Input.touches)
                {
                    if (touch.phase == TouchPhase.Began)
                    {
                        HandleTap(touch.position);
                    }
                }
            }
        }

        private void HandleTap(Vector2 screenPosition)
        {
            // Check if tap is within tap area (if specified)
            if (_tapArea != null && !RectTransformUtility.RectangleContainsScreenPoint(_tapArea, screenPosition, _mainCamera))
            {
                return;
            }

            // Calculate tap value
            double tapValue = CalculateTapValue();

            // Add currency
            if (GameManager.Instance?.CurrencyManager != null)
            {
                GameManager.Instance.CurrencyManager.Add(tapValue);

                // Track lifetime earnings
                GameManager.Instance.SaveManager?.AddLifetimeEarnings(tapValue);
            }

            // Update streak
            _tapStreak++;
            _lastTapTime = Time.time;
            OnTapStreakChanged?.Invoke(_tapStreak);

            // Spawn floating number
            SpawnFloatingNumber(tapValue, screenPosition);

            // Fire event
            OnTap?.Invoke(tapValue, screenPosition);
        }

        /// <summary>
        /// Calculates the current tap value with all multipliers
        /// </summary>
        public double CalculateTapValue()
        {
            return _baseTapValue * _tapUpgradeMultiplier * _prestigeMultiplier;
        }

        /// <summary>
        /// Sets the tap upgrade multiplier (from upgrades)
        /// </summary>
        public void SetTapUpgradeMultiplier(double multiplier)
        {
            _tapUpgradeMultiplier = multiplier;
        }

        /// <summary>
        /// Sets the prestige multiplier
        /// </summary>
        public void SetPrestigeMultiplier(double multiplier)
        {
            _prestigeMultiplier = multiplier;
        }

        /// <summary>
        /// Spawns a floating number at the tap position
        /// </summary>
        private void SpawnFloatingNumber(double value, Vector2 screenPosition)
        {
            if (_floatingNumberPrefab == null) return;

            Transform parent = _floatingNumberParent != null ? _floatingNumberParent : transform;

            GameObject floatingNumber = Instantiate(_floatingNumberPrefab, parent);

            // Convert screen position to world/canvas position
            if (floatingNumber.TryGetComponent<RectTransform>(out var rectTransform))
            {
                rectTransform.position = screenPosition;
            }

            // Set the value text
            if (floatingNumber.TryGetComponent<FloatingNumber>(out var floatingNumberComponent))
            {
                floatingNumberComponent.Initialize(value);
            }
        }

        /// <summary>
        /// Gets the current tap streak
        /// </summary>
        public int GetTapStreak()
        {
            return _tapStreak;
        }
    }
}
