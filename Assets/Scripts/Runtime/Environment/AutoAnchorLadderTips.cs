using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Auto-Anchor Ladder Tips")]
    [ExecuteAlways]
    public class AutoAnchorLadderTips : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_LadderSpriteRenderer;

        [Header("Settings")]
        [SerializeField] private bool m_IsBottomAnchor;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_LadderSpriteRenderer ??= transform.parent.GetComponent<SpriteRenderer>();

        private void Start() => CalculateAnchor();

#if UNITY_EDITOR
        private void Update() => CalculateAnchor();
#endif
        #endregion

        #region Private Methods
        private void CalculateAnchor()
        {
            if (!m_LadderSpriteRenderer)
                return;

            if (m_IsBottomAnchor)
                transform.localPosition = new Vector2(transform.localPosition.x, m_LadderSpriteRenderer.size.y * -.5f);
            else
                transform.localPosition = new Vector2(transform.localPosition.x, m_LadderSpriteRenderer.size.y * .5f);
        }
        #endregion
    }
}