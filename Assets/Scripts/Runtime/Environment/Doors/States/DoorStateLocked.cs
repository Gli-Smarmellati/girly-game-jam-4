using Runtime.Core;
using Runtime.Environment;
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
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
            if (player.Keys != null && player.Keys.UseKey())
            {
                doorContext.currentKeysInserted++; 

                Debug.Log($"Key inserted. Progress: {doorContext.currentKeysInserted} / {doorContext.maxLayers}");

                doorContext.TriggerKeyInserted(doorContext.currentKeysInserted);

                if (doorContext.currentKeysInserted >= doorContext.maxLayers)
                {
                    doorContext.TransitionToState(doorContext.OpeningState);
                }
            }
            else
            {
                Debug.Log("The player has no keys left.");
            }
        }

        public void UpdateState(DoorContext doorContext)
        {
        }
    }
}
