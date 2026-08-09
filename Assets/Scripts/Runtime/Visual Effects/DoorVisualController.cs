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
        [SerializeField] private List<GameObject> m_OnionLayers = new();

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
                m_DoorContext.OnKeyInserted += HandleKeyInserted;
                m_DoorContext.OnDoorOpened += HandleDoorOpened;
            }
        }

        private void OnDisable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnKeyInserted -= HandleKeyInserted;
                m_DoorContext.OnDoorOpened -= HandleDoorOpened;
            }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void HandleKeyInserted(int keysInserted)
        {
            int layerIndex = keysInserted - 1;

            if (layerIndex >= 0 && layerIndex < m_OnionLayers.Count)
            {
                m_OnionLayers[layerIndex].SetActive(true);
            }
        }

        private void HandleDoorOpened()
        {
        }
        #endregion
        }
}