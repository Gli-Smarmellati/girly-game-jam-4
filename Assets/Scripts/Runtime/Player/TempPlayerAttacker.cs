using Runtime.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Runtime.Player
{
    [AddComponentMenu("Temp/Player/Player Attacker (Temp)")]
    [RequireComponent(typeof(PlayerContext))]
    public class TempPlayerAttacker : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InputActionAsset inputActions;
        #endregion

        #region Private Variables
        private PlayerContext _context;

        private InputAction _attackAction;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _context = GetComponent<PlayerContext>();

            _attackAction = inputActions.FindAction("Attack");
            _attackAction.performed += OnAttackPerformed;
        }

        private void OnEnable() => _attackAction.Enable();

        private void OnDisable() => _attackAction.Disable();
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnAttackPerformed(InputAction.CallbackContext context) => _context.PlayerAnimation.PlaySwordSwing();
        #endregion
    }
}