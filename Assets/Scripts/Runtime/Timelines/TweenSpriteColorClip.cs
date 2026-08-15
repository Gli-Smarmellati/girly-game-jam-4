using System.Collections.Generic;
using TweenPlayables;
using UnityEngine;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [ExecuteAlways]
    public class DelegateSpriteColor : DelegatePlayableBase {
        #region Public Variables
        [Header("References")]
        [SerializeField] private List<SpriteRenderer> m_spriteRenderers = new();

        [Header("Settings")]
        [SerializeField] private Gradient m_gradient;
        #endregion

        #region Private Variables
        private float _progress;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Overrides
        public override float GetValue() => _progress;

        public override void SetValue(float evt) {
            _progress = evt;
            m_spriteRenderers.ForEach(sr => sr.color = m_gradient.Evaluate(_progress));
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}