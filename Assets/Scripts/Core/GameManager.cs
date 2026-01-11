using UnityEngine;
using System;

namespace CashMachine.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        Backgrounded
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public event Action<GameState> OnGameStateChanged;

        public GameState CurrentState { get; private set; } = GameState.Playing;

        // Manager references
        public CurrencyManager CurrencyManager { get; private set; }
        public SaveManager SaveManager { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeManagers();
        }

        private void InitializeManagers()
        {
            // Initialize in dependency order
            SaveManager = gameObject.AddComponent<SaveManager>();
            CurrencyManager = gameObject.AddComponent<CurrencyManager>();

            // Load saved data after all managers are initialized
            SaveManager.LoadGame();
        }

        private void Start()
        {
            SetGameState(GameState.Playing);
        }

        public void SetGameState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SetGameState(GameState.Backgrounded);
                SaveManager?.SaveGame();
            }
            else
            {
                SetGameState(GameState.Playing);
                // Calculate offline earnings when returning
                SaveManager?.CalculateOfflineEarnings();
            }
        }

        private void OnApplicationQuit()
        {
            SaveManager?.SaveGame();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SetGameState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
            }
        }
    }
}
