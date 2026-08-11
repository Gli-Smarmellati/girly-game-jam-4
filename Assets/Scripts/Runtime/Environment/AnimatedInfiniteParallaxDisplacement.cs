using UnityEngine;

namespace Runtime.Environment {
    [AddComponentMenu("Environment/Animated Infinite Parallax Displacement")]
    [RequireComponent(typeof(SpriteRenderer))]
    [ExecuteAlways]
    public class AnimatedInfiniteParallaxDisplacement : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_Renderer;

        [Header("Settings")]
        [SerializeField] private float m_DiscreteScrolling;
        [SerializeField] private float m_ScrollSpeedX = 0.1f;
        [SerializeField] private float m_ParallaxSpeedY;
        #endregion

        #region Private Variables
        private float _scrollX;

        private MaterialPropertyBlock _block;

        private static readonly int ShaderProp_ScrollX = Shader.PropertyToID("_ScrollX");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Renderer ??= GetComponent<SpriteRenderer>();
        }

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            _scrollX += Time.unscaledDeltaTime * m_ScrollSpeedX * .1f;
            var discreteScrollX = Mathf.Round(_scrollX * m_DiscreteScrolling) / m_DiscreteScrolling;

            _block ??= new MaterialPropertyBlock();

            m_Renderer.GetPropertyBlock(_block);
            _block.SetFloat(ShaderProp_ScrollX, discreteScrollX);
            m_Renderer.SetPropertyBlock(_block);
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