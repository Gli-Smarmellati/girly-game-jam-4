using CombatSystem.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Runtime.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Camera Shake (Vfx)")]
    [RequireComponent(typeof(CinemachineBrain))]
    public class VfxCameraShake : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_Duration = 0.2f;
        [SerializeField] private float m_Amplitude = 0.15f;
        [SerializeField] private AnimationCurve m_Curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        #endregion

        #region Private Variables
        private CinemachineBrain _brain;
        private Health _health;
        private float _elapsed;
        private Vector3 _offset;
        #endregion

        #region Properties
        private bool IsShaking => _elapsed < m_Duration;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _brain = GetComponent<CinemachineBrain>();
            _elapsed = m_Duration;
        }

        private void OnEnable() => CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);

        private void Start()
        {
            var player = GameManager.Singleton.GetPlayer();

            if (!player)
                return;

            _health = player.Health;
            _health.OnHealthChanged += OnHealthChanged;
        }

        private void Update()
        {
            if (!IsShaking)
            {
                _offset = Vector3.zero;
                return;
            }

            _elapsed += Time.unscaledDeltaTime;

            var strength = m_Amplitude * m_Curve.Evaluate(Mathf.Clamp01(_elapsed / m_Duration));
            var jitter = Random.insideUnitCircle * strength;

            _offset = new Vector3(jitter.x, jitter.y, 0f);
        }

        private void OnDisable() => CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);

        private void OnDestroy()
        {
            if (_health)
                _health.OnHealthChanged -= OnHealthChanged;
        }
        #endregion

        #region Public Methods
        [Button("Test Shake")]
        public void Shake() => _elapsed = 0f;
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnHealthChanged(Health sender, Health.ChangeType changeType, float ratio)
        {
            if (changeType != Health.ChangeType.Damage)
                return;

            Shake();
        }

        private void OnCameraUpdated(CinemachineBrain brain)
        {
            if (brain != _brain)
                return;

            transform.position += _offset;
        }
        #endregion
    }
}
