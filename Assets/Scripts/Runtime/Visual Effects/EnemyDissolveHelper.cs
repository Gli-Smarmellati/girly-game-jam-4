using System.Collections;
using Izinspector.Runtime.PropertyAttributes.Filters;
using JetBrains.Annotations;
using Runtime.AI;
using UnityEngine;

namespace Runtime.VisualEffects
{
    public class EnemyDissolveHelper : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private GameObject m_EnemyObject;

        [Header("Settings")]
        [SerializeField] private float m_DissolveDuration = 2f;
        [SerializeField] private bool m_DestroyOnComplete = true;
        #endregion

        #region Private Variables
        private SpriteRenderer _sprite;

        private Coroutine _dissolveCoroutine;

        private static readonly int ShaderProp_DissolveAmount = Shader.PropertyToID("_DissolveAmount");
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_EnemyObject ??= GetComponentInParent<CharacterContextBase>()?.gameObject;

        private void Awake() => _sprite = GetComponent<SpriteRenderer>();
        #endregion

        #region Public Methods
        [AnimationEvent, UsedImplicitly]
        public void Dissolve()
        {
            if (_dissolveCoroutine != null)
            {
                Debug.LogWarning($"'{name}' is already dissolving...\n", this);
                return;
            }

            if (TryGetComponent<Collider2D>(out var col)) col.enabled = false;
            if (TryGetComponent<Rigidbody2D>(out var rb)) rb.simulated = false;

            _dissolveCoroutine = StartCoroutine(DissolveRoutine());
        }
        #endregion

        #region Private Methods
        private IEnumerator DissolveRoutine()
        {
            Debug.Log("<color=yellow>Iniciando efecto de disolución...</color>");
            float elapsed = 0f;
            MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

            while (elapsed < m_DissolveDuration)
            {
                elapsed += Time.deltaTime;
                float ratio = elapsed / m_DissolveDuration;

                _sprite.GetPropertyBlock(propBlock);
                propBlock.SetFloat(ShaderProp_DissolveAmount, ratio);
                _sprite.SetPropertyBlock(propBlock);

                Debug.Log($"Disolviendo... Tiempo: {elapsed:F2} | Ratio: {ratio:F2}");

                yield return null;
            }

            Debug.Log("<color=red>Disolución terminada. Destruyendo objeto.</color>");
            if (m_DestroyOnComplete)
                Destroy(m_EnemyObject);
        }
        #endregion

        #region Event Methods
        #endregion
    }
}