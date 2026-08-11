using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateUnlocked : IDoorState
    {
        public void EnterState(DoorContext doorContext)
        {
            Debug.Log("State: Door Unlocked");

            doorContext.spriteRenderer.sprite = doorContext.unlockedSprite;
            doorContext.TriggerDoorUnlocked();
            doorContext.OnDoorStateChange?.Invoke(true);
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
        }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player)
        {
            doorContext.TransitionToState(doorContext.OpenedState);
        }

        public void UpdateState(DoorContext doorContext)
        {
        }
    }
}