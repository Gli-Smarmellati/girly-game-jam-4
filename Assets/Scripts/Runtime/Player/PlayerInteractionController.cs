using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Player
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Player/Interaction Controller (Player)")]
    [RequireComponent(typeof(PlayerContext))]
    public class PlayerInteractionController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerContext m_PlayerContext;

        [Space]
        [SerializeField] private InputActionAsset m_InputActions;
        #endregion

        #region Private Variables
        private InputAction _interactAction;

        private bool _canInteract;

        private readonly List<PlayerInt> _interactables = new();
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_PlayerContext = GetComponent<PlayerContext>();
        }

        private void Awake()
        {
            _interactAction = m_InputActions.FindAction("Interact");
            _interactAction.performed += OnInteract;
            _interactAction.canceled += OnInteract;

            _canInteract = true;

            m_PlayerContext.PlayerAnimation.OnAttackStateChanged += OnAttacking;
        }

        private void OnEnable() => _interactAction.Enable();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerInt interactable))
                return;

            interactable.OnVanish += OnInteractableVanish;
            _interactables.Add(interactable);

            if (_canInteract)
                RefreshInteractableListFocus();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerInt interactable))
                return;

            if (!_interactables.Remove(interactable))
                return;

            interactable.OnVanish -= OnInteractableVanish;
            interactable.Unfocus();

            if (_canInteract)
                RefreshInteractableListFocus();
        }

        private void OnDisable() => _interactAction.Disable();

        private void OnDestroy()
        {
            _interactAction.performed -= OnInteract;
            _interactAction.canceled -= OnInteract;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        private void RefreshInteractableListFocus()
        {
            _interactables.Sort();
            _interactables.ForEach(i => i.Unfocus());

            if (_interactables.Count > 0)
                _interactables[0].Focus();
        }

        private void ClearInteractableListFocus()
        {
            _interactables.Sort();
            _interactables.ForEach(i => i.Unfocus());
        }
        #endregion

        #region Event Methods
        private void OnInteract(InputAction.CallbackContext context)
        {
            if (!_canInteract)
                return;

            if (_interactables.Count <= 0)
                return;

            _interactables[0].Interact(m_PlayerContext);
        }

        private void OnInteractableVanish(PlayerInt interactable) => _interactables.Remove(interactable);

        private void OnAttacking(bool attacking)
        {
            if (attacking)
                ClearInteractableListFocus();
            else
                RefreshInteractableListFocus();
        }
        #endregion
    }
}