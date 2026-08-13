using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Turret/Idle (Turret)")]
    [System.Serializable]
    public class TurretIdleState : ContextAwareSSB<TurretContext>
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

        protected override void OnUpdate()
        {
            var target = Context.GetTarget();
            if (!target.IsValid())
                return;

            var dir = target!.Position - Context.GetPivot();
            dir.Normalize();

            var sprite = Context.Sprite;
            sprite.flipX = dir.x < 0f;

            Context.Aim(dir);
        }
        #endregion
    }
}