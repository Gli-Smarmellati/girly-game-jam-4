using ScriptedStateMachine.Runtime.Core;

namespace Runtime.AI.StateMachines
{
    [System.Serializable]
    public abstract class ContextAwareSSC<T> : SSMCondition where T : IContextProvider {
        #region Properties
        public T Context { get; private set; }
        #endregion

        #region Overrides
        protected override void OnInitialize() => Context = Executor.GetComponent<T>();
        #endregion
    }
}