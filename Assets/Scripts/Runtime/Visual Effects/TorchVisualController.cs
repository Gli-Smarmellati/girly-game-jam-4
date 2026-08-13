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
        [Header("References")]
        [SerializeField] private TorchContext _TorchContext;
        [SerializeField] private Light2D _light2D;
        [SerializeField] private TorchFlicker _torchFlicker;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (_light2D == null) _light2D = GetComponentInChildren<Light2D>();
            if (_torchFlicker == null) _torchFlicker = GetComponentInChildren<TorchFlicker>();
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
        }
        #endregion
    }
}
