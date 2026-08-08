using UnityEngine;

namespace Runtime.AI
{
    public class EnemyContext : MonoBehaviour, IContextProvider
    {
        #region Public Variables
        [field: Header("References")]
        [field: SerializeField] public Rigidbody2D Body { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public SpriteRenderer Sprite { get; private set; }

        [Header("Settings")]
        [SerializeField] private Vector2 m_PatrolArea = new(1, 1);
        #endregion

        #region Private Variables
        private Vector2 _originalPosition;
        #endregion

        #region Properties
        public Transform Target { get; private set; }
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Body ??= GetComponent<Rigidbody2D>();
            Animator ??= GetComponentInChildren<Animator>();
            Sprite ??= GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (!Body)
                Body = GetComponent<Rigidbody2D>();
            if (!Animator)
                Animator = GetComponentInChildren<Animator>();
            if (!Sprite)
                Sprite = GetComponentInChildren<SpriteRenderer>();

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

        public void SetTarget(Transform target) => Target = target;
        public void ClearTarget() => Target = null;
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}