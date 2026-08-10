using Izinspector.Runtime.Types;
using Runtime.Core;
using System;
using Izinspector.Runtime.Types;
using Runtime.Player;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Door Context")]
    public class DoorContext : MonoBehaviour
    {
        #region Public Variables
        // Events
        public event Action OnDoorOpened;
        public event Action OnDoorUnlocked;

        // States
        [Header("Configuration")]
        public int keysRequired = 3;

        [Header("Level Transition")]
        public SceneReference sceneToLoad;

        [Header("References")]
        public Collider2D physicalCollider;
        public SpriteRenderer spriteRenderer;

        [Header("Sprites")]
        public Sprite lockedSprite;
        public Sprite unlockedSprite;
        public Sprite openSprite; 

        public DoorStateLocked LockedState { get; private set; }
        public DoorStateUnlocked UnlockedState { get; private set; }
        public DoorStateOpened OpenedState { get; private set; }

        #endregion

        #region Private Variables
        private IDoorState currentState;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            LockedState = new DoorStateLocked();
            UnlockedState = new DoorStateUnlocked();
            OpenedState = new DoorStateOpened();
        }

        private void Start()
        {
            TransitionToState(LockedState);
        }

        private void Update()
        {
            currentState?.UpdateState(this);
        }
        #endregion

        #region Public Methods
        
        // Events
        public void TriggerDoorOpened()
        {
            OnDoorOpened?.Invoke();
        }

        public void TriggerDoorUnlocked()
        {
            OnDoorUnlocked?.Invoke();
        }

        // States
        public void Interact(PlayerContext player)
        {
            currentState?.Interact(this, player);
        }

        public void TransitionToState(IDoorState newState)
        {
            currentState = newState;
            currentState.EnterState(this);
        }
        #endregion

        #region Private Methods
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<PlayerContext>(out var player))
            {
                currentState?.OnPlayerEnterTrigger(this, player);
            }
        }
        #endregion

        #region Event Methods
        #endregion
    }
}