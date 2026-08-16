using System;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Environment.Torch
{
    [AddComponentMenu("Environment/Torch/Torch Context")]
    public class TorchContext : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private float m_LightUpDelay;

        public UnityEvent onTorchLighten;
        public event Action OnTorchLighten;
        #endregion

        #region Public Methods
        public void TriggerTorchLighten()
        {
            if (m_LightUpDelay > 0.01f)
                Invoke(nameof(LightUp), m_LightUpDelay);
            else
                LightUp();

            LightUpInternal();
        }
        #endregion

        #region Private Methods
        private void LightUp() => onTorchLighten?.Invoke();

        private void LightUpInternal() => OnTorchLighten?.Invoke();
        #endregion
    }
}