using Izinspector.Runtime.Types;
using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Turret/Fixed Shoot (Turret)")]
    [System.Serializable]
    public class TurretFixedShootState : ContextAwareSSB<TurretContext>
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
            Context.ShowGhost(true);

            var anim = Context.Animator;
            anim.Play(AnimState_Attack);

            _dispatcher.OnDispatch += OnAnimationEvent;

            Context.ShowGhost(true);
        }

        protected override void OnDisable()
        {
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