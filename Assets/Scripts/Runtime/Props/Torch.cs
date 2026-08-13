using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Ranged;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

namespace Runtime.Props
{
    [AddComponentMenu("Props/Torch")]
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(RangedHitReceiver))]
    public class Torch : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_Animator;
        [SerializeField] private Light2D m_Light;

        [Header("Settings")]
        [SerializeField] private bool m_StartLit = true;

        public UnityEvent onLit;
        #endregion

        #region Private Variables
        private Health _health;
        private RangedHitReceiver _rangedHitReceiver;

        private static readonly int AnimProp_IsLit = Animator.StringToHash("Is Lit");
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _health = GetComponent<Health>();
            _rangedHitReceiver = GetComponent<RangedHitReceiver>();

            m_Animator.SetBool(AnimProp_IsLit, m_StartLit);
            m_Light.enabled = m_StartLit;

            if (m_StartLit)
            {
                CleanUp();
                return;
            }

            _health.OnResurrect += OnResurrect;
        }

        private void OnDestroy() => _health.OnResurrect -= OnResurrect;
        #endregion

        #region Private Methods
        private void CleanUp()
        {
            Destroy(this);
            Destroy(_rangedHitReceiver);
            Destroy(_health);
            if (TryGetComponent(out Collider2D col))
                Destroy(col);
        }
        #endregion

        #region Event Methods
        private void OnResurrect(Health sender)
        {
            m_Animator.SetBool(AnimProp_IsLit, true);
            m_Light.enabled = true;
            onLit?.Invoke();
            CleanUp();
        }
        #endregion
    }
}