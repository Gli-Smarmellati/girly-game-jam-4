using System;
using Runtime.Core;
using Runtime.Player;
using Runtime.Player.Powerups;
using Runtime.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Props
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Props/Powerup Pickup")]
    public class PowerupPickup : MonoBehaviour, PlayerInt
    {
        #region Constants
        private static readonly int AnimState_Closed = Animator.StringToHash("Closed");
        private static readonly int AnimState_Opening = Animator.StringToHash("Opening");
        private static readonly int AnimState_Closing = Animator.StringToHash("Closing");
        private static readonly int AnimState_Empty = Animator.StringToHash("Empty");
        #endregion

        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_Animator;
        [SerializeField] private GameObject m_InteractionIndicator;
        [SerializeField] private GameObject m_PowerupIcon;
        [SerializeField] private SpriteSwap m_TableHighlight;

        [Header("Settings")]
        [SerializeField] private PowerupType m_Powerup;

        public UnityEvent onPickup;

        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Private Variables
        private PlayerPowerupController _powerups;

        private bool _isTaken;
        private bool _isFocused;
        #endregion

        #region Behaviour Callbacks
        private void Start() => RefreshVisual();

        private void OnDisable() => OnVanish?.Invoke(this);

        private void OnDestroy()
        {
            if (_powerups)
                _powerups.OnPowerupChanged -= OnPowerupChanged;
        }
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            if (_isTaken)
                return;

            if (!context.Powerups)
            {
                Debug.LogWarning("Couldn't pick up powerup\nPlayer Context is missing a PowerupController\n", this);
                return;
            }

            if (!_powerups)
            {
                _powerups = context.Powerups;
                _powerups.OnPowerupChanged += OnPowerupChanged;
            }

            _powerups.Apply(m_Powerup);
            onPickup?.Invoke();
        }

        public void Focus()
        {
            _isFocused = true;
            RefreshVisual();
        }

        public void Unfocus()
        {
            _isFocused = false;
            RefreshVisual();
        }
        #endregion

        #region Private Methods
        private void RefreshVisual()
        {
            if (_isTaken)
                PlayState(AnimState_Empty);
            else if (_isFocused)
                PlayState(AnimState_Opening);
            else if (m_Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AnimState_Opening)
                PlayState(AnimState_Closing);
            else
                PlayState(AnimState_Closed);

            m_TableHighlight.Set(!_isTaken);

            var showOnFocus = _isFocused && !_isTaken;
            m_InteractionIndicator.SetActive(showOnFocus);
            m_PowerupIcon.SetActive(showOnFocus);
        }

        private void PlayState(int state)
        {
            if (m_Animator.GetCurrentAnimatorStateInfo(0).shortNameHash == state)
                return;

            m_Animator.Play(state);
        }
        #endregion

        #region Event Methods
        private void OnPowerupChanged(PowerupType type, bool isActive)
        {
            if (type != m_Powerup)
                return;

            _isTaken = isActive;
            RefreshVisual();
        }
        #endregion
    }
}