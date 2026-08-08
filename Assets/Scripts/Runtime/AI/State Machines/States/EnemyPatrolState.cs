using ScriptedStateMachine.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.AI.StateMachines
{
    [AddLogicMenu("Enemy/Patrol (Enemy)")]
    [System.Serializable]
    public class EnemyPatrolState : ContextAwareSSB<EnemyContext>
    {
        #region Public Variables
        [SerializeField] private float m_MoveSpeed = 1f;
        [SerializeField] private bool m_EscapeOnReachEnd = true;
        #endregion

        #region Private Variables
        private int _direction = 1;

        private static readonly int AnimState_Walk = Animator.StringToHash("Walk");
        #endregion

        #region Overrides
        protected override void OnEnable()
        {
            var anim = Context.Animator;
            anim.Play(AnimState_Walk);

            if (m_EscapeOnReachEnd)
                _direction *= -1;
        }

        protected override void OnUpdate()
        {
            var sprite = Context.Sprite;
            sprite.flipX = _direction == -1;
        }

        protected override void OnFixedUpdate()
        {
            var (min, max) = Context.GetPatrolArea();
            var body = Context.Body;

            var nextPosition = body.position + _direction * m_MoveSpeed * Time.fixedDeltaTime * Vector2.right;
            if ((nextPosition.x < min.x && _direction < 0) || (nextPosition.x > max.x && _direction > 0))
            {
                if (m_EscapeOnReachEnd)
                    Escape(); // Move to idle if present
                else
                    _direction *= -1;
            }

            body.MovePosition(nextPosition);
        }
        #endregion
    }
}