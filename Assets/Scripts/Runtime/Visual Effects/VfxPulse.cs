using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Pulse (Vfx)")]
    public class VfxPulse : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_Amount = 0.05f;
        [SerializeField] private float m_Speed = 2f;
        #endregion

        #region Private Variables
        private Vector3 _baseScale;
        private float _elapsed;
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _baseScale = transform.localScale;

        private void OnEnable() => _elapsed = 0f;

        private void Update()
        {
            _elapsed += Time.deltaTime;
            transform.localScale = _baseScale * (1f + Mathf.Sin(_elapsed * m_Speed) * m_Amount);
        }
        #endregion
    }
}