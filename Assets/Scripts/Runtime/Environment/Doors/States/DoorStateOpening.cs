using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateOpening : IDoorState
    {
        private float animationTimer = 0f;
        private float animationDuration = 2f;

        public void EnterState(DoorContext doorContext)
        {
            Debug.Log("State: Opening door....");
            animationTimer = 0f;

            doorContext.doorAnimator?.SetBool("Open", true);
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
            Debug.Log("Door opening, you can't interact.");
        }

        public void UpdateState(DoorContext doorContext)
        {
            animationTimer += Time.deltaTime;

            if (animationTimer >= animationDuration)
            {
                doorContext.TransitionToState(doorContext.OpenedState);
            }
        }
    }
}