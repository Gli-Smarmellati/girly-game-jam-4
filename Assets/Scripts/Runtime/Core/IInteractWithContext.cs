using System;
using Runtime.AI;

namespace Runtime.Core
{
    public interface IInteractWithContext<T> : IComparable<IInteractWithContext<T>> where T : IContextProvider
    {
        #region Properties
        public int Priority => 0;
        #endregion

        #region Events
        public event Action<IInteractWithContext<T>> OnVanish;
        #endregion

        #region Public Methods
        public void Interact(T context);

        public void Focus() { }
        public void Unfocus() { }
        #endregion

        #region Overrides
        int IComparable<IInteractWithContext<T>>.CompareTo(IInteractWithContext<T> other) => Priority.CompareTo(other.Priority);
        #endregion
    }
}