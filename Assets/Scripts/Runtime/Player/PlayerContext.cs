using CombatSystem.Runtime.Core;
using Runtime.AI;
using Runtime.Core;
using Runtime.Player.Powerups;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Context")]
    public class PlayerContext : MonoBehaviour, IContextProvider, ITarget
    {
        #region Public Variables
        [field: Header("References")]
        [field: SerializeField] public Health Health { get; private set; }
        [field: SerializeField] public PlayerMovementController PlayerMovement { get; private set; }
        [field: SerializeField] public PlayerWeaponsController Weapons { get; private set; }
        [field: SerializeField] public PlayerPowerupController Powerups { get; private set; }
        [field: SerializeField] public PlayerInteractionController PlayerInteraction { get; private set; }
        [field: SerializeField] public PlayerAnimation PlayerAnimation { get; private set; }
        [field: SerializeField] public KeysHolder Keys { get; private set; }

        [Space]
        [SerializeField] private Transform m_AimTargetOverride;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        public Vector3 Position => m_AimTargetOverride ? m_AimTargetOverride.position : transform.position;
        public Transform Transform => m_AimTargetOverride ?? transform;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Health ??= GetComponent<Health>();
            PlayerMovement ??= GetComponent<PlayerMovementController>();
            Weapons ??= GetComponent<PlayerWeaponsController>();
            Powerups ??= GetComponent<PlayerPowerupController>();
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
        private void OnGameStateChanged(GameState gameState, TutorialInfoSO tutorial)
        {
            switch (gameState)
            {
                case GameState.Paused or GameState.Tutorial:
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