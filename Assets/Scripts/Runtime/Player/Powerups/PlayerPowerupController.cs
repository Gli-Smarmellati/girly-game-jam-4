using CombatSystem.Runtime.Core;
using Components;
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
        #endregion

        #region Private Variables
        private float[] _remaining;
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
                    m_Powerups[i].gameObject.SetActive(false);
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
                m_Powerups[i].gameObject.SetActive(true);
                return;
            }

            Debug.LogWarning($"No powerup component found for type {type}\n");
        }

        public void Clear()
        {
            foreach (PowerupBase powerup in m_Powerups)
                powerup.gameObject.SetActive(false);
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