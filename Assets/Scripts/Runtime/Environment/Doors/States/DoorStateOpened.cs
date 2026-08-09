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

            if (doorContext.physicalCollider != null)
            {
                doorContext.physicalCollider.enabled = false;
            }

            throw new System.NotImplementedException();
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
            throw new System.NotImplementedException();
        }

        public void UpdateState(DoorContext doorContext)
        {
            throw new System.NotImplementedException();
        }
    }
}
