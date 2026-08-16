using Runtime.Player;
using SmartUI.Runtime.UI;
using UnityEngine;

namespace Runtime.Environment
{
    public class DoorStateOpened : IDoorState
    {
        private DoorContext doorContext;

        public bool CanInteract => doorContext.sceneToLoad;

        public void EnterState(DoorContext doorContext)
        {
            // Debug.Log("State: Open Door.");

            this.doorContext = doorContext;
            doorContext.spriteRenderer.sprite = doorContext.openSprite;

            if (doorContext.physicalCollider != null)
            {
                doorContext.physicalCollider.enabled = false;
            }

            doorContext.TriggerDoorOpened();
        }

        public void Interact(DoorContext doorContext, PlayerContext player)
        {
            if (doorContext.sceneToLoad)
            {
                // Debug.Log("Loading next level via UiLoadingScreen.");
                UiLoadingScreen.Singleton?.TryLoadScenes(doorContext.sceneToLoad);
            }
            else
            {
                // It's intended now, and it's because the door is just an obstacle
                // Debug.LogWarning("Scene to load is not assigned on this door!");
            }
        }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player) { }

        public void UpdateState(DoorContext doorContext) { }
    }
}