using Runtime.Core;
using Runtime.Player;

namespace Runtime.Environment
{
    public interface IDoorState
    {
        #region Properties
        #endregion

        #region Public Methods
        void EnterState(DoorContext doorContext);
        void UpdateState(DoorContext doorContext);
        void Interact(DoorContext doorContext, PlayerContext player);
        void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player);
        #endregion
    }
}