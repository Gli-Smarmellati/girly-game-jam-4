using CombatSystem.Runtime.Core;
using CombatSystem.Runtime.Melee;
using FMODUnity;
using UnityEngine;

namespace Runtime.Utility {
    [RequireComponent(typeof(HitBox2D))]
    public class HitBoxHitSound : MonoBehaviour {
        #region Public Variables
        [SerializeField] private EventReference m_HitSound;
        #endregion

        #region Private Variables
        private HitBox2D _hitBox;
        #endregion

        #region Behaviour Callbacks
        private void Awake() {
            _hitBox = GetComponent<HitBox2D>();

            _hitBox.OnDidHit += OnDidHit;
        }
        #endregion

        #region Private Methods
        private void OnDidHit(Health targetHealth, AttackData2DSO attackData) => RuntimeManager.PlayOneShot(m_HitSound, transform.position);
        #endregion
    }
}