using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Auto-Size Ladder Length")]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    [ExecuteAlways]
    public class AutoSizeLadderLength : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;
        [SerializeField] private BoxCollider2D m_BoxCollider;

        [Header("Settings")]
        [SerializeField] private bool m_OffsetToBottom = true;
        [SerializeField] private Vector2 m_Padding;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_SpriteRenderer ??= GetComponent<SpriteRenderer>();
            m_BoxCollider ??= GetComponent<BoxCollider2D>();
        }

        private void Start() => CalculateSize();

#if UNITY_EDITOR
        private void Update() => CalculateSize();
#endif
        #endregion

        #region Private Methods
        private void CalculateSize()
        {
            m_BoxCollider.size = new Vector2(m_SpriteRenderer.size.x + m_Padding.x, m_SpriteRenderer.size.y + m_Padding.y);

            if (m_OffsetToBottom)
                m_BoxCollider.offset = new Vector2(m_BoxCollider.offset.x, -m_SpriteRenderer.size.y * .5f);
        }
        #endregion
    }
}