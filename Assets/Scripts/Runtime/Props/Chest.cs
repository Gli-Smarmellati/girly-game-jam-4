using System;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Runtime.Core;
using Runtime.Player;
using UnityEngine;

namespace Runtime.Props
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Props/Chest")]
    public class Chest : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_Animator;
        [SerializeField] private Collider2D m_TriggerCollider;

        [Space]
        [SerializeField] private GameObject m_Highlight;

        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Private Variables
        private static readonly int AnimProp_IsOpen = Animator.StringToHash("Is Open");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnDisable()
        {
            m_TriggerCollider.enabled = false;
            OnVanish?.Invoke(this);
        }
        #endregion

        #region Overrides
        public void Interact(PlayerContext context)
        {
            m_Animator.SetBool(AnimProp_IsOpen, true);
            enabled = false;
        }

        public void Focus() => m_Highlight.SetActive(true);
        public void Unfocus() => m_Highlight.SetActive(false);
        #endregion

        #region Public Methods
        [AnimationEvent]
        public void OnOpened()
        {
            // TODO - Idk drop loot?
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}