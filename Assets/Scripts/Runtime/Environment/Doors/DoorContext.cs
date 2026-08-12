using Izinspector.Runtime.Types;
using System;
using Runtime.Core;
using Runtime.Player;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Environment
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Environment/Door Context")]
    public class DoorContext : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        // Events
        public event Action OnDoorOpened;
        public event Action OnDoorUnlocked;

        public event Action<PlayerInt> OnVanish;

        // States
        [Header("Configuration")]
        public int keysRequired = 3;

        [field: Space]
        [field: SerializeField] public int Priority { get; private set; } = -1;

        [Header("Level Transition")]
        public SceneReference sceneToLoad;

        [Header("References")]
        public Collider2D physicalCollider;
        public SpriteRenderer spriteRenderer;
        [SerializeField] private GameObject highlight;

        [Header("Sprites")]
        public Sprite lockedSprite;
        public Sprite unlockedSprite;
        public Sprite openSprite;

        public UnityEvent<bool> OnDoorStateChange;
        #endregion

        #region Private Variables
        private IDoorState currentState;
        #endregion

        #region Properties
        public DoorStateLocked LockedState { get; private set; }
        public DoorStateUnlocked UnlockedState { get; private set; }
        public DoorStateOpened OpenedState { get; private set; }
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            LockedState = new DoorStateLocked();
            UnlockedState = new DoorStateUnlocked();
            OpenedState = new DoorStateOpened();

            Unfocus();
        }

        private void Start() => TransitionToState(LockedState);

        private void Update() => currentState?.UpdateState(this);

        private void OnDisable() => OnVanish?.Invoke(this);
        #endregion

        #region Overrides
        public void Interact(PlayerContext player) => currentState?.Interact(this, player);

        public void Focus() => highlight?.SetActive(currentState is not DoorStateLocked);

        public void Unfocus() => highlight?.SetActive(false);
        #endregion

        #region Public Methods
        public void TriggerDoorOpened() => OnDoorOpened?.Invoke();

        public void TriggerDoorUnlocked() => OnDoorUnlocked?.Invoke();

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