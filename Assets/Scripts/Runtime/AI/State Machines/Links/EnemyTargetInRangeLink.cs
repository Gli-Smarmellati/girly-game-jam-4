using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Enemy/Is Target In Range (Enemy)")]
    [System.Serializable]
    public class EnemyTargetInRangeLink : ContextAwareSSC<EnemyContext>
    {
        #region Public Variables
        [SerializeField] private float m_Range = 1f;
        [SerializeField] private bool m_Invert;
        #endregion

        #region Overrides
        protected override bool OnEvaluate()
        {
            var target = Context.Target;
            if (!target)
                return false;

            var dist = Vector2.Distance(target.position, transform.position);
            return dist <= m_Range;
        }

        protected override void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, m_Range);
            Gizmos.color = Color.white;
        }
        #endregion
    }
}