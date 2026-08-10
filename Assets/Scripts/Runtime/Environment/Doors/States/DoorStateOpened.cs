using Runtime.Core;
using Runtime.Environment;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateOpened : IDoorState
    {
        public void EnterState(DoorContext doorContext)
        {
            Debug.Log("State: Open Door.");

            doorContext.spriteRenderer.sprite = doorContext.openSprite;

            if (doorContext.physicalCollider != null)
            {
                doorContext.physicalCollider.enabled = false;
            }

            doorContext.TriggerDoorOpened();
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
        }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player)
        {
        }

        public void UpdateState(DoorContext doorContext)
        {
        }
    }
}
