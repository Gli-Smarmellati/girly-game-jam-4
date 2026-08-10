using System.Collections.Generic;
using UnityEngine;
using Runtime.Environment;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Visual Effects/Door Visual Controller")]
    public class DoorVisualController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private DoorContext m_DoorContext;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnEnable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnDoorUnlocked += HandleDoorUnlocked;
                m_DoorContext.OnDoorOpened += HandleDoorOpened;
            }
        }

        private void OnDisable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnDoorUnlocked -= HandleDoorUnlocked;
                m_DoorContext.OnDoorOpened -= HandleDoorOpened;
            }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void HandleDoorUnlocked()
        {
        }

        private void HandleDoorOpened()
        {
        }
        #endregion
        }
}