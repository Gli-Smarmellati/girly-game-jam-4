using UnityEngine;

namespace Runtime.Player.Powerups
{
    public abstract class PowerupBase : MonoBehaviour
    {
        #region Public Variables
        [Header("Powerup")]
        [SerializeField] private PowerupType m_Type;
        #endregion

        #region Properties
        public PowerupType Type => m_Type;
        #endregion
    }
}