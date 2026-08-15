using Runtime.Environment;
using Runtime.Environment.Torch;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Visual Effects/Torch Visual Controller")]
    public class TorchVisualController : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [FormerlySerializedAs("_lightenAtStart")]
        [SerializeField] private bool m_StartLit;

        [Header("References")]
        [FormerlySerializedAs("_TorchContext")]
        [SerializeField] private TorchContext m_TorchContext;
        [FormerlySerializedAs("_Light2D")]
        [SerializeField] private Light2D m_Light2D;
        [FormerlySerializedAs("_torchFlicker")]
        [SerializeField] private TorchFlicker m_TorchFlicker;
        [SerializeField] private Animator m_Animator;
        #endregion

        #region Private Variables
        private static readonly int AnimProp_IsLit = Animator.StringToHash("Lighten");
        #endregion

        #region Properties
        public bool isStartLitLit => m_StartLit;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (!m_Light2D)
                m_Light2D = GetComponentInChildren<Light2D>();
            if (!m_TorchFlicker)
                m_TorchFlicker = GetComponentInChildren<TorchFlicker>();
            if (!m_Animator)
                m_Animator = GetComponentInChildren<Animator>();

            UpdateVisualState(m_StartLit);
        }

        private void OnEnable()
        {
            if (m_TorchContext)
            {
                m_TorchContext.OnTorchLighten += HandleTorchLighten;
            }
        }

        private void OnDisable()
        {
            if (m_TorchContext)
            {
                m_TorchContext.OnTorchLighten -= HandleTorchLighten;
            }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void HandleTorchLighten()
        {
            m_Light2D.enabled = true;
            m_TorchFlicker.SetFlickeringState(true);
            m_Animator.SetBool(AnimProp_IsLit, true);
        }

        private void UpdateVisualState(bool isLit)
        {
            m_Light2D.enabled = isLit;
            m_TorchFlicker.SetFlickeringState(isLit);
            m_Animator.SetBool(AnimProp_IsLit, isLit);
        }
        #endregion
    }
}