using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Characters/Has Target (Character)")]
    [System.Serializable]
    public class CharacterHasTargetLink : ContextAwareSSC<CharacterContextBase>
    {
        #region Public Variables
        [SerializeField] private bool m_Invert;
        #endregion

        #region Overrides
        protected override bool OnEvaluate() => Context.GetTarget().IsValid() ^ m_Invert;
        #endregion
    }
}