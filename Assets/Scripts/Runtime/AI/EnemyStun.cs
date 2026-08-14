using Components;
using UnityEngine;

namespace Runtime.AI
{
    [AddComponentMenu("/")]
    public class EnemyStun : MonoBehaviour
    {
        #region Constants
        private static readonly int AnimState_Cry = Animator.StringToHash("Cry");
        #endregion

        #region Private Variables
        private MachineExecutor _executor;
        private Animator _animator;
        private float _remaining;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _executor = GetComponent<MachineExecutor>();
            _animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            _remaining -= Time.deltaTime;

            if (_remaining <= 0f)
            {
                Destroy(this);
                return;
            }

            _executor.enabled = false;
        }

        private void OnDestroy()
        {
            if (_executor)
                _executor.enabled = true;
        }
        #endregion

        #region Public Methods
        public void Stun(float duration)
        {
            _remaining = Mathf.Max(_remaining, duration);
            _executor.enabled = false;
            _animator.Play(AnimState_Cry);
        }
        #endregion
    }
}