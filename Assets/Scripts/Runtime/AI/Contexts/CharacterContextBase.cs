using CombatSystem.Runtime.Core;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.AI
{
    public abstract class CharacterContextBase : MonoBehaviour, IContextProvider
    {
        #region Public Variables
        [field: Header("References")]
        [field: SerializeField] public Rigidbody2D Body { get; private set; }
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public SpriteRenderer Sprite { get; private set; }
        [field: SerializeField] public Health Health { get; private set; }
        #endregion

        #region Private Variables
        private ITarget _target;
        #endregion

        #region Behaviour Callbacks
        protected virtual void OnValidate()
        {
            Body ??= GetComponent<Rigidbody2D>();
            Animator ??= GetComponentInChildren<Animator>();
            Sprite ??= GetComponentInChildren<SpriteRenderer>();
            Health ??= GetComponent<Health>();
        }

        protected virtual void Awake()
        {
            if (!Body)
                Body = GetComponent<Rigidbody2D>();
            if (!Animator)
                Animator = GetComponentInChildren<Animator>();
            if (!Sprite)
                Sprite = GetComponentInChildren<SpriteRenderer>();
            if (!Health)
                Health = GetComponent<Health>();
        }
        #endregion

        #region Public Methods
        [CanBeNull] public ITarget GetTarget() => _target;
        public void SetTarget(ITarget target) => _target = target;
        public void ClearTarget() => _target = null;
        #endregion
    }
}