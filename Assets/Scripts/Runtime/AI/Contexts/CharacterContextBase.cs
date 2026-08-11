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
        #endregion

        #region Properties
        public Transform Target { get; private set; }
        #endregion

        #region Behaviour Callbacks
        protected virtual void OnValidate()
        {
            Body ??= GetComponent<Rigidbody2D>();
            Animator ??= GetComponentInChildren<Animator>();
            Sprite ??= GetComponentInChildren<SpriteRenderer>();
        }

        protected virtual void Awake()
        {
            if (!Body)
                Body = GetComponent<Rigidbody2D>();
            if (!Animator)
                Animator = GetComponentInChildren<Animator>();
            if (!Sprite)
                Sprite = GetComponentInChildren<SpriteRenderer>();
        }
        #endregion

        #region Public Methods
        public void SetTarget(Transform target) => Target = target;
        public void ClearTarget() => Target = null;
        #endregion
    }
}