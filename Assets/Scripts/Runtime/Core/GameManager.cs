using System.Linq;
using CombatSystem.Runtime.Core;
using Izinspector.Runtime.Types;
using Runtime.Player;
using UnityEngine;

namespace Runtime.Core
{
    public delegate void GameLostEventHandler(string loseReason);

    public enum GameState {
        Playing,
        Paused,
        GameOver
    }

    [AddComponentMenu("Core/Game Manager")]
    public class GameManager : SingletonBehaviour<GameManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerContext m_Player;

        [Header("Settings")]
        [SerializeField, TextArea(2, 4)] private string m_playerDeathLoseReason;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        public GameState State { get; private set; }

        public static GameLostEventHandler OnGameLost;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Player)
                m_Player = FindAnyObjectByType<PlayerContext>();
        }

        protected override void OnAwaken()
        {
            m_Player.Health.OnDeath += OnPlayerDeath;

            State = GameState.Playing;
        }
        #endregion

        #region Public Methods
        public PlayerContext GetPlayer() => m_Player;

        public void LoseGame(string reason)
        {
            if (State == GameState.GameOver)
            {
                Debug.LogWarning("Game is already over\n", this);
                return;
            }

            State = GameState.GameOver;
            OnGameLost?.Invoke($"{reason}\n\nDo you wish to try again?");
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnPlayerDeath(Health sender) => LoseGame(m_playerDeathLoseReason);
        #endregion
    }
}