using CombatSystem.Runtime.Core;
using UnityEngine;

namespace Runtime.Player.Powerups
{
    [AddComponentMenu("Player/Powerup Controller (Player)")]
    public class PlayerPowerupController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health m_Health;
        [SerializeField] private PowerupBase[] m_Powerups;

        [Header("Settings")]
        [SerializeField] private bool m_LoseOnDamage = true;
        #endregion

        #region Properties
        public PowerupType Current { get; private set; } = PowerupType.None;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Health)
                m_Health = GetComponentInParent<Health>();

            m_Powerups = GetComponentsInChildren<PowerupBase>(true);
        }

        private void Awake() => Clear();

        private void OnEnable()
        {
            if (!m_Health)
                return;

            m_Health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (m_Health)
                m_Health.OnHealthChanged -= OnHealthChanged;
        }
        #endregion

        #region Public Methods
        public void Apply(PowerupType type)
        {
            Clear();

            foreach (PowerupBase powerup in m_Powerups)
            {
                if (powerup.Type != type)
                    continue;

                powerup.gameObject.SetActive(true);
                Current = type;
                return;
            }

            Debug.LogWarning($"No powerup component found for type {type}\n");
        }

        public void Clear()
        {
            foreach (PowerupBase powerup in m_Powerups)
                powerup.gameObject.SetActive(false);

            Current = PowerupType.None;
        }
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (!m_LoseOnDamage || changeType != Health.ChangeType.Damage)
                return;

            Clear();
        }
        #endregion
    }
}