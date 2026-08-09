using UnityEngine;

namespace Runtime.AI {
    [AddComponentMenu("AI/Contexts/Turret Context")]
    public class TurretContext : CharacterContextBase
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Transform m_Muzzle;
        [SerializeField] private SpriteRenderer m_ProjectileGhost;
        #endregion

        #region Behaviour Callbacks
        protected override void Awake() {
            base.Awake();

            ShowGhost(false);
        }

        private void OnDrawGizmosSelected()
        {
            if (!m_Muzzle)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(m_Muzzle.position, 0.1f);
            Gizmos.color = Color.white;
        }
        #endregion

        #region Public Methods
        public void ShowGhost(bool show) => m_ProjectileGhost.enabled = show;

        public void Aim(Vector2 direction) => m_Muzzle.right = direction;
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}