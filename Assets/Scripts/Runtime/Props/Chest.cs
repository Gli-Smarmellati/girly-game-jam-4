using System;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Izinspector.Runtime.Types;
using JetBrains.Annotations;
using Runtime.Core;
using Runtime.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Props
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Props/Chest")]
    public class Chest : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_Animator;
        [SerializeField] private AnimatorEventDispatcher m_Dispatcher;
        [SerializeField] private Collider2D m_TriggerCollider;
        [SerializeField] private GameObject m_Highlight;

        [Header("Settings")]
        [SerializeField, Min(0)] private int m_KeysRequired;

        [Space]
        public UnityEvent onOpened;

        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Private Variables
        private static readonly int AnimProp_IsOpen = Animator.StringToHash("Is Open");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Animator)
                m_Animator = GetComponentInChildren<Animator>();

            if (!m_TriggerCollider)
                m_TriggerCollider = GetComponent<Collider2D>();
        }

        private void Awake()
        {
            m_Dispatcher.OnDispatch += OnDispatch;
            Unfocus();
        }

        private void OnDisable()
        {
            m_TriggerCollider.enabled = false;
            Unfocus();
            OnVanish?.Invoke(this);
        }
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            if (!TryUseKeys(context))
                return;

            m_Animator.SetBool(AnimProp_IsOpen, true);
            enabled = false;
        }

        public void Focus() => m_Highlight.SetActive(true);
        public void Unfocus() => m_Highlight.SetActive(false);
        #endregion

        #region Public Methods
        [AnimationEvent, UsedImplicitly]
        public void OnOpened() => onOpened?.Invoke();
        #endregion

        #region Private Methods
        private bool TryUseKeys(PlayerContext context)
        {
            if (m_KeysRequired <= 0)
                return true;

            if (context.Keys.UseKey(m_KeysRequired))
                return true;

            context.Keys.Shake();
            return false;
        }
        #endregion

        #region Event Methods
        private void OnDispatch(AnimationEvent evt) => onOpened?.Invoke();
        #endregion
    }
}