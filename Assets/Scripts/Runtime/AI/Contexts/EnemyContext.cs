using UnityEngine;

namespace Runtime.AI
{
    [AddComponentMenu("AI/Contexts/Enemy Context")]
    public class EnemyContext : CharacterContextBase
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private Vector2 m_PatrolArea = new(1, 1);
        #endregion

        #region Private Variables
        private Vector2 _originalPosition;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();
            _originalPosition = transform.position;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            var width = m_PatrolArea.x + m_PatrolArea.y;
            if (Application.isPlaying)
                Gizmos.DrawWireCube(_originalPosition - Vector2.right * (m_PatrolArea.x - m_PatrolArea.y) * .5f, new Vector2(width, 0.1f));
            else
                Gizmos.DrawWireCube(transform.position - Vector3.right * (m_PatrolArea.x - m_PatrolArea.y) * .5f, new Vector2(width, 0.1f));

            Gizmos.color = Color.white;
        }
        #endregion

        #region Public Methods
        public (Vector2 left, Vector2 right) GetPatrolArea()
        {
            return (_originalPosition - Vector2.right * m_PatrolArea.x,
                _originalPosition + Vector2.right * m_PatrolArea.y);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}