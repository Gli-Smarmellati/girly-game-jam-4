using CombatSystem.Runtime.Core;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Core/Player Context")]
    public class PlayerContext : MonoBehaviour
    {
        #region Public Variables
        [field: Header("References")]
        [field: SerializeField] public Health Health { get; private set; }
        [field: SerializeField] public PlayerMovementController PlayerMovement { get; private set; }
        [field: SerializeField] public KeysHolder Keys { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}