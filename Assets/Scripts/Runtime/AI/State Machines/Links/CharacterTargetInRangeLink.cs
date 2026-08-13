using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Characters/Is Target In Range (Character)")]
    [System.Serializable]
    public class CharacterTargetInRangeLink : ContextAwareSSC<CharacterContextBase>
    {
        #region Public Variables
        [SerializeField] private float m_Range = 1f;
        [SerializeField] private bool m_Invert;
        #endregion

        #region Overrides
        protected override bool OnEvaluate()
        {
            var target = Context.GetTarget();
            if (!target.IsValid())
                return false;

            var dist = Vector2.Distance(target!.Position, transform.position);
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