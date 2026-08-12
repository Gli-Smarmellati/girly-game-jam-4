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
            _health.OnResurrect += OnResurrect;
        }

        private void OnDestroy() => _health.OnResurrect -= OnResurrect;
        #endregion

        #region Event Methods
        private void OnResurrect(Health sender)
        {
            m_Animator.SetBool(AnimProp_IsLit, true);
            m_Light.enabled = true;
            onLit?.Invoke();
            Destroy(this);
        }
        #endregion
    }
}