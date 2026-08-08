using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines {
    [AddLogicMenu("Enemy/Chase (Enemy)")]
    [System.Serializable]
    public class EnemyChaseState : ContextAwareSSB<EnemyContext>
    {
        #region Public Variables
        [SerializeField] private float m_MoveSpeed = 2f;
        [SerializeField] private float m_AnimSpeedModifier = 1.25f;
        #endregion

        #region Private Variables
        private int _direction = 1;

        private static readonly int AnimState_Run = Animator.StringToHash("Run");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var target = Context.Target;
            if (!target)
            {
                Debug.LogWarning("[SSM] 'Enemy Chase State' failed to start\nTarget was null\n", Executor);
                Escape();
                return;
            }

            var anim = Context.Animator;
            anim.Play(AnimState_Run);
            anim.speed = m_AnimSpeedModifier;
        }

        protected override void OnUpdate()
        {
            var sprite = Context.Sprite;
            sprite.flipX = _direction == -1;
        }

        protected override void OnFixedUpdate()
        {
            var target = Context.Target;
            if (!target)
            {
                Escape();
                return;
            }

            var dir = target.position - transform.position;
            dir.y = 0f;
            dir.Normalize();
            _direction = (int)Mathf.Sign(dir.x);

            var body = Context.Body;

            var nextPosition = body.position + _direction * m_MoveSpeed * Time.fixedDeltaTime * Vector2.right;
            body.MovePosition(nextPosition);
        }

        protected override void OnDisable()
        {
            var anim = Context.Animator;
            anim.speed = 1f;
        }
        #endregion
    }
}