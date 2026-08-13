using System;
using UnityEngine;

namespace Runtime.Environment.Torch
{
    [AddComponentMenu("Environment/Torch/Torch Context")]
    public class TorchContext : MonoBehaviour
    {
        #region Public Variables
        public event Action OnTorchLighten;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        public void TriggerTorchLighten()
        {
            OnTorchLighten?.Invoke();
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}
