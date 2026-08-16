using CombatSystem.Runtime.Core;
using FMODUnity;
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

        [Space]
        [SerializeField] private bool m_LoseOnDuration = false;
        [SerializeField, Min(0.1f)] private float m_Duration = 10f;

        [Space]
        [SerializeField] private EventReference m_GainPowerupSound;
        #endregion

        #region Private Variables
        private float[] _remaining;
        #endregion

        #region Properties
        public delegate void PowerupChangedEventHandler(PowerupType type, bool isActive);
        public event PowerupChangedEventHandler OnPowerupChanged;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Health)
                m_Health = GetComponentInParent<Health>();

            m_Powerups = GetComponentsInChildren<PowerupBase>(true);
        }

        private void Awake()
        {
            _remaining = new float[m_Powerups.Length];
            Clear();
        }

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

        private void Update()
        {
            if (!m_LoseOnDuration)
                return;

            for (var i = 0; i < m_Powerups.Length; i++)
            {
                if (!m_Powerups[i].gameObject.activeSelf)
                    continue;

                _remaining[i] -= Time.deltaTime;

                if (_remaining[i] <= 0f)
                    SetPowerupActive(i, false);
            }
        }
        #endregion

        #region Public Methods
        public void Apply(PowerupType type)
        {
            for (var i = 0; i < m_Powerups.Length; i++)
            {
                if (m_Powerups[i].Type != type)
                    continue;

                _remaining[i] = m_Duration;
                SetPowerupActive(i, true);
                return;
            }

            Debug.LogWarning($"No powerup component found for type {type}\n");
        }

        public void Clear()
        {
            for (var i = 0; i < m_Powerups.Length; i++)
                SetPowerupActive(i, false);
        }
        #endregion

        #region Private Methods
        private void SetPowerupActive(int index, bool active)
        {
            var powerup = m_Powerups[index];

            if (powerup.gameObject.activeSelf == active)
                return;

            powerup.gameObject.SetActive(active);
            RuntimeManager.PlayOneShotAttached(m_GainPowerupSound, gameObject);
            OnPowerupChanged?.Invoke(powerup.Type, active);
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