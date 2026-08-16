using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateLocked : IDoorState
    {
        public bool CanInteract => false;

        public void EnterState(DoorContext doorContext)
        {
            // Debug.Log("State: Door Blocked");

            if (doorContext.physicalCollider != null)
            {
                doorContext.physicalCollider.enabled = true;
            }

            doorContext.OnDoorStateChange?.Invoke(false);
        }

        public void Interact(DoorContext doorContext, PlayerContext player) { }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player)
        {
            if (player.Keys && player.Keys.KeyCount >= doorContext.keysRequired)
            {
                player.Keys.UseKey(doorContext.keysRequired);
                // Debug.Log("Door unlocked");

                doorContext.TransitionToState(doorContext.UnlockedState);
            }
            else
            {
                var missingKeys = doorContext.keysRequired - player.Keys.KeyCount;
                player.Keys.Shake();
                // Debug.Log($"Not enough keys! You need {missingKeys} more.");
            }
        }

        public void UpdateState(DoorContext doorContext) { }
    }
}