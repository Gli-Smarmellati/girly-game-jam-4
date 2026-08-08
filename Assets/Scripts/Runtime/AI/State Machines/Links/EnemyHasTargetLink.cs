using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Enemy/Has Target (Enemy)")]
    [System.Serializable]
    public class EnemyHasTargetLink : ContextAwareSSC<EnemyContext>
    {
        #region Public Variables
        [SerializeField] private bool m_Invert;
        #endregion

        #region Overrides
        protected override bool OnEvaluate() => Context.Target ^ m_Invert;
        #endregion
    }
}