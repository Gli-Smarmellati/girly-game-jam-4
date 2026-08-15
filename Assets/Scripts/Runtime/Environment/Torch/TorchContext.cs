using System;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Environment.Torch
{
    [AddComponentMenu("Environment/Torch/Torch Context")]
    public class TorchContext : MonoBehaviour
    {
        #region Public Variables
        public UnityEvent onTorchLighten;
        public event Action OnTorchLighten;
        #endregion

        #region Public Methods
        public void TriggerTorchLighten()
        {
            onTorchLighten?.Invoke();
            OnTorchLighten?.Invoke();
        }
        #endregion
    }
}