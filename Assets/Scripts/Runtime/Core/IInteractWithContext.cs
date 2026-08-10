using System;
using Runtime.AI;
using Runtime.Player;

namespace Runtime.Core
{
    public interface IInteractWithContext<in T> where T : IContextProvider
    {
        public event Action<IInteractWithContext<T>> OnVanish;

        public void Interact(T context);
    }
}