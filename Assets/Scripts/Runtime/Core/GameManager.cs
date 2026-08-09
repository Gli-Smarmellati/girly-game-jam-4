using Izinspector.Runtime.Types;
using Runtime.Player;
using UnityEngine;

namespace Runtime.Core
{
    [AddComponentMenu("Core/Game Manager")]
    public class GameManager : SingletonBehaviour<GameManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerContext m_Player;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_Player)
                m_Player = FindAnyObjectByType<PlayerContext>();
        }
        #endregion

        #region Public Methods
        public PlayerContext GetPlayer() => m_Player;
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}