using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateLocked : IDoorState
    {
        public void EnterState(DoorContext doorContext)
        {
            Debug.Log("State: Door Blocked");

            if (doorContext.physicalCollider != null)
            {
                doorContext.physicalCollider.enabled = true;
            }

            doorContext.OnDoorStateChange?.Invoke(false);
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
        }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player)
        {
            if (player.Keys != null && player.Keys.KeyCount >= doorContext.keysRequired)
            {
                player.Keys.UseKey(doorContext.keysRequired);
                Debug.Log("Door unlocked");

                doorContext.TransitionToState(doorContext.UnlockedState);
            }
            else
            {
                int missingKeys = doorContext.keysRequired - player.Keys.KeyCount;
                Debug.Log($"Not enough keys! You need {missingKeys} more.");
            }
        }

        public void UpdateState(DoorContext doorContext)
        {
        }
    }
}