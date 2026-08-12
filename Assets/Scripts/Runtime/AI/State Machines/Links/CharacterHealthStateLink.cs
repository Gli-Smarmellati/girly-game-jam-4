using CombatSystem.Runtime.Core;
using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Characters/Health State (Character)")]
    [System.Serializable]
    public class CharacterHealthStateLink : ContextAwareSSC<CharacterContextBase>
    {
        #region Check Type
        private enum CheckType {
            Resurrection,
            Death
        }
        #endregion

        #region Public Variables
        [SerializeField] private CheckType m_CheckType;
        [SerializeField] private bool m_OnlyOnce;
        #endregion

        #region Private Variables
        private bool _triggered;
        #endregion

        #region Overrides
        protected override void OnEnable() {
            _triggered = false;

            switch (m_CheckType) {
                case CheckType.Death:
                    Context.Health.OnDeath += DoTrigger;
                    break;
                case CheckType.Resurrection:
                    Context.Health.OnResurrect += DoTrigger;
                    break;
            }
        }

        protected override bool OnEvaluate() => _triggered;

        protected override void OnTraverse() {
            _triggered = false;

            if (!m_OnlyOnce)
                return;
        }

        protected override void OnDisable() {
            switch (m_CheckType) {
                case CheckType.Death:
                    Context.Health.OnDeath -= DoTrigger;
                    break;
                case CheckType.Resurrection:
                    Context.Health.OnResurrect -= DoTrigger;
                    break;
            }
        }
        #endregion

        #region Event Methods
        private void DoTrigger(Health sender) => _triggered = true;
        #endregion
    }
}