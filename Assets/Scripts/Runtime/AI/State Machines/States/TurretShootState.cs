using Izinspector.Runtime.Types;
using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Turret/Shoot (Turret)")]
    [System.Serializable]
    public class TurretShootState : ContextAwareSSB<TurretContext>
    {
        #region Private Variables
        private AnimatorEventDispatcher _dispatcher;

        private ITarget _targetCached;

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
            _targetCached = Context.GetTarget();
            if (!_targetCached.IsValid())
            {
                Debug.LogWarning("[SSM] 'Turret Shoot State' failed to start\nTarget was null\n", Executor);
                Escape();
                return;
            }

            Context.ShowGhost(true);

            var dir = _targetCached!.Position - Context.GetPivot();
            dir.Normalize();

            var sprite = Context.Sprite;
            sprite.flipX = dir.x < 0f;

            var anim = Context.Animator;
            anim.Play(AnimState_Attack);

            _dispatcher.OnDispatch += OnAnimationEvent;
        }

        protected override void OnUpdate()
        {
            Context.ShowGhost(_targetCached.IsValid());
            if (!_targetCached.IsValid())
                return;

            var dir = _targetCached.Position - Context.GetPivot();
            dir.Normalize();

            var sprite = Context.Sprite;
            sprite.flipX = dir.x < 0f;

            Context.Aim(dir);
        }

        protected override void OnDisable()
        {
            _targetCached = null;
            Context.ShowGhost(false);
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