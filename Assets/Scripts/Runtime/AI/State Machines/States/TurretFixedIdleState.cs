using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Turret/Fixed Idle (Turret)")]
    [System.Serializable]
    public class TurretFixedIdleState : ContextAwareSSB<TurretContext>
    {
        #region Private Variables
        private static readonly int AnimState_Idle = Animator.StringToHash("Idle");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var anim = Context.Animator;
            anim.Play(AnimState_Idle);

            var body = Context.Body;
            body.linearVelocityX = 0f;
        }
        #endregion
    }
}