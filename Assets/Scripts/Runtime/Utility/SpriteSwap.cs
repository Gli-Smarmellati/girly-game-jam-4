using UnityEngine;

namespace Runtime.Utility {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteSwap : MonoBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;

        [Header("Settings")]
        [SerializeField] private Sprite m_Swap;
        #endregion

        #region Private Variables
        private Sprite _original;
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _original = m_SpriteRenderer.sprite;
        #endregion

        #region Public Methods
        public void Set(bool swap) => m_SpriteRenderer.sprite = swap ? m_Swap : _original;
        #endregion
    }
}