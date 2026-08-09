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
        public event Action<int> OnKeyInserted;
        public event Action OnDoorOpened;

        // States
        [Header("Configuration")]
        public int maxLayers = 3;
        public int currentKeysInserted = 0;
        public SceneReference nextScene; // TODO - Implement next scene loading...

        [Header("References")]
        public Collider physicalCollider;
        public Animator doorAnimator;

        public DoorStateLocked LockedState { get; private set; }
        public DoorStateOpening OpeningState { get; private set; }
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
            OpeningState = new DoorStateOpening();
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
        public void TriggerKeyInserted(int currentKeys)
        {
            OnKeyInserted?.Invoke(currentKeys);
        }

        public void TriggerDoorOpened()
        {
            OnDoorOpened?.Invoke();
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
        #endregion

        #region Event Methods
        #endregion
    }
}