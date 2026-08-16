using CombatSystem.Runtime.Core;
using Izinspector.Runtime.Types;
using Runtime.Environment;
using Runtime.Player;
using Runtime.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Core
{
    public delegate void GameStateChangeEventHandler(GameState state, TutorialInfoSO tutorial = null);
    public delegate void GameEndEventHandler(string endingReason);

    public enum GameState {
        Playing,
        Paused,
        Tutorial,
        GameOver
    }

    [AddComponentMenu("Core/Game Manager")]
    public class GameManager : SingletonBehaviour<GameManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerContext m_Player;
        [SerializeField] private DoorContext m_Door;

        [Header("Settings")]
        [SerializeField, TextArea(2, 4)] private string m_playerDeathLoseReason;

        [Header("Inputs")]
        [SerializeField] private InputActionAsset m_Inputs;
        #endregion

        #region Private Variables
        private InputAction _pauseAction;
        #endregion

        #region Properties
        public GameState State { get; private set; }

        public static GameStateChangeEventHandler OnGameStateChanged;
        public static GameEndEventHandler OnGameEnd;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
#if UNITY_EDITOR
            if (!transform.root.parent)
                return;
#endif

            if (!m_Player)
                m_Player = FindAnyObjectByType<PlayerContext>();
            if (!m_Door)
                m_Door = FindAnyObjectByType<DoorContext>();
        }

        protected override void OnAwaken()
        {
            if (m_Player)
                m_Player.Health.OnDeath += OnPlayerDeath;

            _pauseAction = m_Inputs.FindAction("Pause");
            _pauseAction.performed += OnPauseInput;
            _pauseAction.Enable();

            State = GameState.Playing;
        }

        private void Start()
        {
            if (LogInfo()) Debug.Log($"GameManager started as {State}\n");
            OnGameStateChanged?.Invoke(State);
        }

        protected override void OnBeforeDestroy()
        {
            ResumeGame();

            _pauseAction.performed -= OnPauseInput;
            _pauseAction.Disable();
        }
        #endregion

        #region Public Methods
        public PlayerContext GetPlayer() => m_Player;

        public DoorContext GetDoor() => m_Door;

        public void PauseGame()
        {
            if (State != GameState.Playing)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't pause the game\nGame is not running\n", this);
                return;
            }

            State = GameState.Paused;
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused && State != GameState.Tutorial)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't resume the game\nGame is not paused\n", this);
                return;
            }

            State = GameState.Playing;
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 1;
        }

        public void RequestTutorial(TutorialInfoSO tutorial)
        {
            if (State != GameState.Playing && State != GameState.Tutorial)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't request tutorial\nGame is not running and it's not in a tutorial either\n", this);
                return;
            }

            State = GameState.Tutorial;
            OnGameStateChanged?.Invoke(State, tutorial);
            Time.timeScale = 0;
        }

        public void LoseGame(string reason)
        {
            if (State == GameState.GameOver)
            {
                if (LogWarning()) Debug.LogWarning("Game is already over\n", this);
                return;
            }

            State = GameState.GameOver;
            OnGameEnd?.Invoke($"{reason}\n\nDo you wish to try again?");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }

        public void WinGame(string reason)
        {
            if (State == GameState.GameOver)
            {
                if (LogWarning()) Debug.LogWarning("Game is already over\n", this);
                return;
            }

            State = GameState.GameOver;
            OnGameEnd?.Invoke($"{reason}\n\nThanks for playing!");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnPauseInput(InputAction.CallbackContext context)
        {
            if (State == GameState.Playing)
                PauseGame();
            else if (State == GameState.Paused)
                ResumeGame();
        }

        private void OnPlayerDeath(Health sender) => LoseGame(m_playerDeathLoseReason);
        #endregion
    }
}