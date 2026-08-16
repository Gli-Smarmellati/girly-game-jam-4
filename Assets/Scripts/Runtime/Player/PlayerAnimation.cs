using CombatSystem.Runtime.Melee;
using Runtime.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime
{
    public class PlayerAnimation : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private Animator animator;

        [Header("Facing")]
        [SerializeField] private Transform directionPivot;

        [Header("Aim Pivots")]
        [SerializeField] private Transform headPivot;
        [SerializeField] private Transform rightArmPivot;
        [SerializeField] private Transform leftArmPivot;

        [Header("Weapon")]
        [SerializeField] private Transform leftHandPoint;
        [SerializeField] private Transform leftHandTarget;
        [SerializeField] private ParryBox2D parryBox;

        [Header("Aim")]
        [SerializeField] private float armAimSmoothing = 20f;
        [SerializeField] private float headAimSmoothing = 12f;
        [SerializeField] private float headRotationLimit = 15f;

        [Header("Mouse Idle")]
        [SerializeField] private float mouseIdleTime = 1.5f;
        [SerializeField] private float mouseMovementThreshold = 1f;

        [Header("Angle Offsets")]
        [SerializeField] private float rightArmAngleOffset;
        [SerializeField] private float leftArmAngleOffset;
        [SerializeField] private float headAngleOffset;

        public event System.Action<bool> OnAttackStateChanged;

        private Camera _camera;

        private Vector2 _aimPosition;
        private Vector2 _lastMousePosition;

        private float _mouseIdleTimer;

        private bool _aimActive = true;
        private bool _facingRight = true;
        private bool _wasGrounded = true;
        private bool _wasAttacking;

        private static readonly int Speed =
            Animator.StringToHash("Speed");

        private static readonly int Grounded =
            Animator.StringToHash("Grounded");

        private static readonly int VerticalSpeed =
            Animator.StringToHash("VerticalSpeed");

        private static readonly int Land =
            Animator.StringToHash("Land");

        private static readonly int ArmsRelaxed =
            Animator.StringToHash("ArmsRelaxed");

        private static readonly int RunDirection =
            Animator.StringToHash("RunDirection");

        private static readonly int SwordSwing =
            Animator.StringToHash("SwordSwing");

        private static readonly int AttackHash =
            Animator.StringToHash("AttackHash");

        private static readonly int WeaponIndex
            = Animator.StringToHash("Weapon");

        private void Awake()
        {
            _camera = Camera.main;

            _lastMousePosition =
                Mouse.current.position.ReadValue();

            SetWeaponIndex(0);
        }


        private void Update()
        {
            UpdateMouse();
            UpdateAimPosition();

            RefreshAttackState();

            animator.SetBool(
                ArmsRelaxed,
                !_aimActive || !HasWeapon()
            );
        }

        private void LateUpdate()
        {
            UpdateFacing();

            if (_aimActive && HasWeapon())
            {
                AimRightArm();
                AimLeftHandToTarget();
                AimHead();
            }
            else
            {
                RotateTowards(
                    rightArmPivot,
                    0f,
                    armAimSmoothing
                );

                RotateTowards(
                    leftArmPivot,
                    0f,
                    armAimSmoothing
                );

                RotateTowards(
                    headPivot,
                    0f,
                    headAimSmoothing
                );
            }
        }


        public void SetMovementState(
            bool grounded,
            float horizontalInput,
            float verticalVelocity)
        {
            bool moving =
                !Mathf.Approximately(
                    horizontalInput,
                    0f
                );

            animator.SetFloat(
                Speed,
                moving ? 1f : 0f
            );

            animator.SetBool(
                Grounded,
                grounded
            );

            animator.SetFloat(
                VerticalSpeed,
                verticalVelocity
            );

            if (moving)
            {
                bool movingForward =
                    (_facingRight && horizontalInput > 0f) ||
                    (!_facingRight && horizontalInput < 0f);

                animator.SetFloat(
                    RunDirection,
                    movingForward ? 1f : -1f
                );
            }

            if (grounded && !_wasGrounded)
            {
                animator.SetTrigger(Land);
            }

            _wasGrounded = grounded;
        }

        public bool HasWeapon() => animator.GetInteger(WeaponIndex) > 0;

        public int GetWeaponIndex() => animator.GetInteger(WeaponIndex);

        public void SetWeaponIndex(int weaponIndex)
        {
            animator.SetBool(SwordSwing, false);
            animator.SetInteger(WeaponIndex, weaponIndex);
            parryBox.gameObject.SetActive(weaponIndex == 3);
        }

        public bool IsAttacking()
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.tagHash == AttackHash)
                return true;

            var transInfo = animator.GetAnimatorTransitionInfo(0);
            return transInfo.userNameHash == AttackHash;
        }

        public void Attack()
        {
            if (!HasWeapon())
                return;

            if (IsAttacking())
                return;

            animator.SetTrigger(SwordSwing);
        }

        private void RefreshAttackState()
        {
            var isAttacking = IsAttacking();
            if (isAttacking == _wasAttacking)
                return;

            OnAttackStateChanged?.Invoke(isAttacking);
            _wasAttacking = isAttacking;
        }

        private void UpdateMouse()
        {
            if (GameManager.Singleton.State != GameState.Playing)
                return;

            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            var mouseDelta = Vector2.Distance(
                mousePosition,
                _lastMousePosition
            );

            if (mouseDelta > mouseMovementThreshold)
            {
                _mouseIdleTimer = 0f;
                _aimActive = true;
            }
            else
            {
                _mouseIdleTimer += Time.deltaTime;

                if (mouseIdleTime > 0 && _mouseIdleTimer >= mouseIdleTime)
                {
                    _aimActive = false;
                }
            }

            _lastMousePosition = mousePosition;
        }


        private void UpdateAimPosition()
        {
            if (GameManager.Singleton.State != GameState.Playing)
                return;

            Vector2 mouse =
                Mouse.current.position.ReadValue();

            Vector3 worldPosition =
                _camera.ScreenToWorldPoint(
                    new Vector3(
                        mouse.x,
                        mouse.y,
                        Mathf.Abs(
                            _camera.transform.position.z -
                            transform.position.z
                        )
                    )
                );

            _aimPosition = worldPosition;
        }


        private void UpdateFacing()
        {
            if (!_aimActive)
            {
                return;
            }

            bool faceRight =
                _aimPosition.x >=
                directionPivot.position.x;

            if (faceRight == _facingRight)
            {
                return;
            }

            _facingRight = faceRight;

            Vector3 scale =
                directionPivot.localScale;

            scale.x =
                Mathf.Abs(scale.x) *
                (_facingRight ? 1f : -1f);

            directionPivot.localScale = scale;
        }


        private void AimRightArm()
        {
            float angle =
                GetAngleToTarget(
                    rightArmPivot,
                    _aimPosition
                );

            angle += rightArmAngleOffset;

            RotateTowards(
                rightArmPivot,
                angle,
                armAimSmoothing
            );
        }


        private void AimLeftHandToTarget()
        {
            Vector3 localHandPosition =
                leftArmPivot.parent.InverseTransformPoint(
                    leftHandPoint.position
                );

            Vector3 localTargetPosition =
                leftArmPivot.parent.InverseTransformPoint(
                    leftHandTarget.position
                );

            Vector2 handDirection =
                localHandPosition -
                leftArmPivot.localPosition;

            Vector2 targetDirection =
                localTargetPosition -
                leftArmPivot.localPosition;

            float correctionAngle =
                Vector2.SignedAngle(
                    handDirection,
                    targetDirection
                );

            float targetAngle =
                leftArmPivot.localEulerAngles.z +
                correctionAngle +
                leftArmAngleOffset;

            RotateTowards(
                leftArmPivot,
                targetAngle,
                armAimSmoothing
            );
        }


        private void AimHead()
        {
            float angle =
                GetAngleToTarget(
                    headPivot,
                    _aimPosition
                );

            angle += headAngleOffset;

            angle = Mathf.Clamp(
                angle,
                -headRotationLimit,
                headRotationLimit
            );

            RotateTowards(
                headPivot,
                angle,
                headAimSmoothing
            );
        }


        private float GetAngleToTarget(
            Transform pivot,
            Vector3 target)
        {
            Vector3 localTarget =
                pivot.parent.InverseTransformPoint(
                    target
                );

            Vector2 direction =
                localTarget -
                pivot.localPosition;

            return Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;
        }


        private void RotateTowards(
            Transform target,
            float targetAngle,
            float smoothing)
        {
            float angle =
                Mathf.LerpAngle(
                    target.localEulerAngles.z,
                    targetAngle,
                    1f -
                    Mathf.Exp(
                        -smoothing *
                        Time.deltaTime
                    )
                );

            target.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    angle
                );
        }
    }
}