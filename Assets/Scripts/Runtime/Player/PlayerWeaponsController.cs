using Runtime.Props;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Weapons Controller")]
    public class PlayerWeaponsController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InputActionAsset inputActions;

        public event System.Action<int> OnWeaponChanged;
        #endregion

        #region Private Variables
        private PlayerContext _context;

        private InputAction _attackAction;
        private InputAction _dropWeaponAction;
        #endregion

        #region Properties
        public WeaponPickup CurrentWeapon { get; private set; }
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _context = GetComponent<PlayerContext>();

            _attackAction = inputActions.FindAction("Attack");
            _attackAction.performed += OnAttack;

            _dropWeaponAction = inputActions.FindAction("DropWeapon");
            _dropWeaponAction.performed += OnDropWeapon;
        }

        private void OnDestroy()
        {
            _attackAction.performed -= OnAttack;
            _dropWeaponAction.performed -= OnDropWeapon;
        }
        #endregion

        #region Public Methods
        public void PickupWeapon(WeaponPickup weapon)
        {
            CurrentWeapon?.DropAt(transform.position);
            CurrentWeapon = weapon;

            if (!CurrentWeapon)
                ClearWeapon();
            else
                TakeWeapon();
        }

        public void DropWeapon()
        {
            if (!CurrentWeapon)
                return;

            CurrentWeapon?.DropAt(transform.position);
            ClearWeapon();
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnAttack(InputAction.CallbackContext context)
        {
            if (!_context.PlayerAnimation.IsAttacking())
                _context.PlayerAnimation.Attack();
        }

        private void OnDropWeapon(InputAction.CallbackContext context) => DropWeapon();
        #endregion

        #region Utility Methods
        private void TakeWeapon()
        {
            var data = CurrentWeapon.GetData();
            var weaponIndex = data.GetAnimatorIndex();

            _context.PlayerAnimation.SetWeaponIndex(weaponIndex);
            OnWeaponChanged?.Invoke(weaponIndex);
        }

        private void ClearWeapon()
        {
            CurrentWeapon = null;
            _context.PlayerAnimation.SetWeaponIndex(0);
            OnWeaponChanged?.Invoke(0);
        }
        #endregion
    }
}