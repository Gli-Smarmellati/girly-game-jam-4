using UnityEngine;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Animation Time")]
    [RequireComponent(typeof(Animator))]
    public class AnimationTime : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private float m_LoopTime = 1f;
        #endregion

        #region Private Variables
        private Animator _animator;

        private static readonly int AnimProp_Time = Animator.StringToHash("_Time");
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _animator = GetComponent<Animator>();

        private void Update() => _animator.SetFloat(AnimProp_Time, Time.time % m_LoopTime);
        #endregion
    }
}