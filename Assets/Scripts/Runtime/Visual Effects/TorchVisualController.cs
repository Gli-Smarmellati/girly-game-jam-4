using Runtime.Environment;
using Runtime.Environment.Torch;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Visual Effects/Torch Visual Controller")]
    public class TorchVisualController : MonoBehaviour
    {
        #region Public Variables       
        #endregion

        #region Private Variables
        [Header("Settings")]
        [SerializeField] private bool _lightenAtStart = false;

        [Header("References")]
        [SerializeField] private TorchContext _TorchContext;
        [SerializeField] private Light2D _light2D;
        [SerializeField] private TorchFlicker _torchFlicker;
        [SerializeField] private Animator m_Animator;

        private static readonly int AnimProp_IsLit = Animator.StringToHash("Lighten");
        #endregion

        #region Properties
        public bool IsStartLit => _lightenAtStart;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (_light2D == null) _light2D = GetComponentInChildren<Light2D>();
            if (_torchFlicker == null) _torchFlicker = GetComponentInChildren<TorchFlicker>();
            if (m_Animator == null) m_Animator = GetComponentInChildren<Animator>();

            UpdateVisualState(_lightenAtStart);
        }

        private void OnEnable()
        {
            if (_TorchContext)
            {
                _TorchContext.OnTorchLighten += HandleTorchLighten;
            }
        }

        private void OnDisable()
        {
            if (_TorchContext)
            {
                _TorchContext.OnTorchLighten -= HandleTorchLighten;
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
            if (_light2D != null)
            {
                _light2D.enabled = true;
            }

            if (_torchFlicker != null)
            {
                _torchFlicker.SetFlickeringState(true);
            }

            if (m_Animator != null)
            {
                m_Animator.SetBool(AnimProp_IsLit, true);
            }            
        }

        private void UpdateVisualState(bool isLit)
        {
            if (_light2D != null) _light2D.enabled = isLit;
            if (_torchFlicker != null) _torchFlicker.SetFlickeringState(isLit);

            if (m_Animator != null && m_Animator.gameObject.activeInHierarchy)
            {
                m_Animator.SetBool(AnimProp_IsLit, isLit);
            }
        }
        #endregion
    }
}