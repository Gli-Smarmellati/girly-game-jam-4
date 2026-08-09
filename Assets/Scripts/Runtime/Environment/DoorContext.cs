using System;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Door Context")]
    public class DoorContext : MonoBehaviour
    {
        #region Public Variables
        public event Action<int> OnKeyInserted;
        public event Action OnDoorOpened;
        #endregion

        #region Private Variables

        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        public void TriggerKeyInserted(int currentKeys)
        {
            OnKeyInserted?.Invoke(currentKeys);
        }

        public void TriggerDoorOpened()
        {
            OnDoorOpened?.Invoke();
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}