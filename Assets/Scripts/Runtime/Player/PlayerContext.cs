using CombatSystem.Runtime.Core;
using Runtime.AI;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Context")]
    public class PlayerContext : MonoBehaviour, IContextProvider
    {
        #region Public Variables
        [field: Header("References")]
        [field: SerializeField] public Health Health { get; private set; }
        [field: SerializeField] public PlayerMovementController PlayerMovement { get; private set; }
        [field: SerializeField] public PlayerInteractionController PlayerInteraction { get; private set; }
        [field: SerializeField] public PlayerAnimation PlayerAnimation { get; private set; }
        [field: SerializeField] public KeysHolder Keys { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Health ??= GetComponent<Health>();
            PlayerMovement ??= GetComponent<PlayerMovementController>();
            PlayerInteraction ??= GetComponent<PlayerInteractionController>();
            Keys ??= GetComponent<KeysHolder>();
            PlayerAnimation ??= GetComponent<PlayerAnimation>();
        }

        private void Awake() => GameManager.OnGameStateChanged += OnGameStateChanged;

        private void OnDestroy() => GameManager.OnGameStateChanged -= OnGameStateChanged;
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState gameState)
        {
            switch (gameState)
            {
                case GameState.Paused:
                    Health.enabled = false;
                    PlayerMovement.enabled = false;
                    PlayerInteraction.enabled = false;
                    break;
                case GameState.Playing:
                    Health.enabled = true;
                    PlayerMovement.enabled = true;
                    PlayerInteraction.enabled = true;
                    break;
            }
        }
        #endregion
    }
}