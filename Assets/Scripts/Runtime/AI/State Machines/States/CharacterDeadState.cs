using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Characters/Dead (Character)")]
    [System.Serializable]
    public class CharacterDeadState : ContextAwareSSB<CharacterContextBase>
    {
        #region Types
        private enum RigidbodyAction
        {
            None,
            MakeKinematic,
            EnableGravity,
        }
        #endregion

        #region Public Variables
        [SerializeField] private RigidbodyAction m_RigidbodyAction = RigidbodyAction.MakeKinematic;
        [SerializeField] private float m_GravityScale = 1f;
        #endregion

        #region Private Variables
        private static readonly int AnimState_Fall = Animator.StringToHash("Fall");
        private static readonly int AnimState_Death = Animator.StringToHash("Death");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var anim = Context.Animator;
            var body = Context.Body;
            body.linearVelocityX = 0f;

            switch (m_RigidbodyAction)
            {
                case RigidbodyAction.MakeKinematic:
                    body.bodyType = RigidbodyType2D.Kinematic;
                    anim.Play(AnimState_Death);
                    break;
                case RigidbodyAction.EnableGravity:
                    body.gravityScale = m_GravityScale;
                    body.bodyType = RigidbodyType2D.Dynamic;
                    anim.Play(AnimState_Fall);
                    break;
                default:
                    anim.Play(AnimState_Death);
                    break;
            }
        }

        protected override void OnCollisionEnter2D(Collision2D other)
        {
            /*if (!other.gameObject.CompareTag("Ground"))
                return;*/

            var anim = Context.Animator;
            anim.Play(AnimState_Death);
        }
        #endregion
    }
}