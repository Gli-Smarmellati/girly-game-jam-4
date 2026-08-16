using System;
using CombatSystem.Runtime.Core;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Izinspector.Runtime.Types;
using JetBrains.Annotations;
using Runtime.Core;
using Runtime.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Props
{
    [AddComponentMenu("Props/Breakable Prop")]
    [RequireComponent(typeof(Health))]
    public class BreakableProp : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Health m_Health;
        [SerializeField] private Animator m_Animator;

        [Space]
        [SerializeField] private GameObject m_Highlight;
        [SerializeField] private GameObject m_Decorators;

        public UnityEvent onBroken;
        #endregion

        #region Private Variables
        private Collider2D _collider;

        private PlayerContext _player;

        private static readonly int AnimProp_Break = Animator.StringToHash("Break");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Health ??= GetComponent<Health>();
            m_Animator ??= GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
        }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();

            m_Health.OnDeath += OnDeath;

            if (m_Animator.gameObject != gameObject)
            {
                var dispatcher = m_Animator.gameObject.AddComponent<AnimatorEventDispatcher>();
                dispatcher.OnDispatch += OnDispatch;
            }

            Unfocus();
        }

        private void Start()
        {
            _player = GameManager.Singleton.GetPlayer();
            _player.Weapons.OnWeaponChanged += OnPlayerWeaponChanged;

            OnPlayerWeaponChanged(_player.PlayerAnimation.GetWeaponIndex());
        }

        private void OnDestroy()
        {
            _player.Weapons.OnWeaponChanged -= OnPlayerWeaponChanged;
            m_Health.OnDeath -= OnDeath;

            Unfocus();
        }
        #endregion

        #region Public Methods
        [AnimationEvent, UsedImplicitly]
        public void Break()
        {
            onBroken?.Invoke();
            Destroy(this);
        }
        #endregion

        #region Private Methods
        private void Focus() => m_Highlight.SetActive(true);

        private void Unfocus() => m_Highlight.SetActive(false);
        #endregion

        #region Event Methods
        private void OnDeath(Health sender)
        {
            if (_collider)
                Destroy(_collider);
            Destroy(m_Decorators);

            m_Animator.SetTrigger(AnimProp_Break);
            enabled = false;
        }

        private void OnDispatch(AnimationEvent evt)
        {
            if (evt.functionName == "Break")
                return;

            onBroken?.Invoke();
            Destroy(this);
        }

        private void OnPlayerWeaponChanged(int weaponIndex)
        {
            if (weaponIndex != 0)
                Focus();
            else
                Unfocus();
        }
        #endregion
    }
}