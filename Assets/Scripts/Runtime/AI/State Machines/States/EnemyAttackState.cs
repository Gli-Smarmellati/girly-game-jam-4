using Izinspector.Runtime.Types;
using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Enemy/Attack (Enemy)")]
    [System.Serializable]
    public class EnemyAttackState : ContextAwareSSB<EnemyContext>
    {
        #region Private Variables
        private AnimatorEventDispatcher _dispatcher;

        private static readonly int AnimState_Attack = Animator.StringToHash("Attack");
        #endregion

        #region Overrides
        protected override void OnInitialize()
        {
            base.OnInitialize();

            _dispatcher = Context.Animator.GetComponent<AnimatorEventDispatcher>();
        }

        protected override void OnEnable()
        {
            var target = Context.GetTarget();
            if (!target.IsValid())
            {
                Debug.LogWarning("[SSM] 'Enemy Attack State' failed to start\nTarget was null\n", Executor);
                Escape();
                return;
            }

            var dir = target!.Position - transform.position;
            dir.y = 0f;
            dir.Normalize();

            var sprite = Context.Sprite;
            sprite.flipX = dir.x < 0f;

            var anim = Context.Animator;
            anim.Play(AnimState_Attack);

            var body = Context.Body;
            body.linearVelocityX = 0f;

            _dispatcher.OnDispatch += OnAnimationEvent;
        }

        protected override void OnDisable()
        {
            _dispatcher.OnDispatch -= OnAnimationEvent;
        }
        #endregion

        #region Event Methods
        private void OnAnimationEvent(AnimationEvent evt)
        {
            if (evt.stringParameter != "AttackEnd")
                return;

            Escape();
        }
        #endregion
    }
}