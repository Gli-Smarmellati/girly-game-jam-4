using Runtime.Core;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Key Pickup")]
    [RequireComponent(typeof(Collider2D))]
    public class KeyPickup : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private int m_KeysGiven = 1;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerContext>(out var playerContext))
            {
                if (playerContext.Keys != null)
                {
                    playerContext.Keys.AddKey(m_KeysGiven);
                    Destroy(gameObject);
                }
            }
        }
        #endregion

            #region Public Methods
            #endregion

            #region Private Methods
            #endregion

            #region Event Methods
            #endregion
    }
}