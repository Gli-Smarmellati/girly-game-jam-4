using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Spikes/Spikes (Spikes)")]
    [System.Serializable]
    public class SpikesState : ContextAwareSSB<SpikesContext>
    {
        #region Private Variables
        private static readonly int AnimProp_ThornsOut = Animator.StringToHash("Thorns Out");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var target = Context.GetTarget();
            if (!target.IsValid())
            {
                Debug.LogWarning("[SSM] 'Spikes Attack State' failed to start\nTarget was null\n", Executor);
                Escape();
                return;
            }

            var anim = Context.Animator;
            anim.SetBool(AnimProp_ThornsOut, true);
        }

        protected override void OnDisable()
        {
            var anim = Context.Animator;
            anim.SetBool(AnimProp_ThornsOut, false);
        }
        #endregion
    }
}