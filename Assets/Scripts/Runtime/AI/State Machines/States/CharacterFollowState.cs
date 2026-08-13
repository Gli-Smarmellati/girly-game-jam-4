using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Characters/Follow (Character)")]
    [System.Serializable]
    public class CharacterFollowState : ContextAwareSSB<CharacterContextBase>
    {
        #region Public Variables
        [SerializeField] private float m_MoveSpeed = 1f;
        [SerializeField] private float m_StoppingDistance = 0.5f;
        #endregion

        #region Private Variables
        private int _direction = 1;

        private static readonly int AnimState_Run = Animator.StringToHash("Run");
        private static readonly int AnimState_Idle = Animator.StringToHash("Idle");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var target = Context.GetTarget();
            if (target.IsValid())
                return;

            Debug.LogWarning("[SSM] 'Character Follow State' failed to start\nTarget was null\n", Executor);
            Escape();
        }

        protected override void OnUpdate()
        {
            var sprite = Context.Sprite;
            sprite.flipX = _direction == -1;



            var target = Context.GetTarget();
            if (!target.IsValid())
            {
                EnsureIdleAnimation();
                return;
            }

            var dist = Vector2.Distance(transform.position, target!.Position);
            if (dist < m_StoppingDistance)
                EnsureIdleAnimation();
            else
                EnsureRunningAnimation();
        }

        protected override void OnFixedUpdate()
        {
            var target = Context.GetTarget();
            if (!target.IsValid())
                return;

            var dir = target!.Position - transform.position;
            dir.y = 0f;
            dir.Normalize();
            _direction = (int)Mathf.Sign(dir.x);

            var body = Context.Body;

            var nextPosition = body.position + _direction * m_MoveSpeed * Time.fixedDeltaTime * Vector2.right;
            body.MovePosition(nextPosition);
        }
        #endregion

        #region Private Methods
        private void EnsureIdleAnimation()
        {
            var anim = Context.Animator;
            var sInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (sInfo.shortNameHash == AnimState_Idle)
                return;

            anim.Play(AnimState_Idle);
        }

        private void EnsureRunningAnimation()
        {
            var anim = Context.Animator;
            var sInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (sInfo.shortNameHash == AnimState_Run)
                return;

            anim.Play(AnimState_Run);
        }
        #endregion
    }
}