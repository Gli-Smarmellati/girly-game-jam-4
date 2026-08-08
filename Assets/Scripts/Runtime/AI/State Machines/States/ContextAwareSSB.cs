using ScriptedStateMachine.Runtime.Core;

namespace Runtime.AI.StateMachines
{
    [System.Serializable]
    public abstract class ContextAwareSSB<T> : SSMBehaviour where T : IContextProvider
    {
        #region Properties
        protected T Context { get; private set; }
        #endregion

        #region Overrides
        protected override void OnInitialize() => Context = Executor.GetComponent<T>();
        #endregion
    }
}