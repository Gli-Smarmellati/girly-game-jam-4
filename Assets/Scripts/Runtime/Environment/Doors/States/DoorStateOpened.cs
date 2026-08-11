using Izinspector.Runtime.Types;
using Runtime.Player;
using Runtime.Environment;
using SmartUI.Runtime.UI;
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
            if (doorContext.sceneToLoad != null)
            {
                Debug.Log("Loading next level via UiLoadingScreen.");
                UiLoadingScreen.Singleton.TryLoadScenes(doorContext.sceneToLoad);
            }
            else
            {
                Debug.LogWarning("Scene to load is not assigned on this door!");
            }
        }

        public void OnPlayerEnterTrigger(DoorContext doorContext, PlayerContext player)
        {

        }

        public void UpdateState(DoorContext doorContext)
        {
        }
    }
}