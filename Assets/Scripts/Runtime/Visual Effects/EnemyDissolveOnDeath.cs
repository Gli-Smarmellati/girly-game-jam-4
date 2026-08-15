using CombatSystem.Runtime.Core;
using System.Collections;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [RequireComponent(typeof(Health))]
    public class EnemyDissolveOnDeath : MonoBehaviour
    {
        #region Public Variables
        #endregion

        #region Private Variables
        [Header("Settings")]
        [SerializeField] private float m_DissolveDuration = 2f;
        [SerializeField] private bool m_DestroyOnComplete = true;

        private SpriteRenderer _sprite;
        private Health _health;
        private static readonly int DissolveAmountProp = Shader.PropertyToID("_DissolveAmount");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _health.OnDeath += HandleDeath;
        }

        private void OnDisable()
        {
            _health.OnDeath -= HandleDeath;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        private void HandleDeath(Health sender)
        {
            if (TryGetComponent<Collider2D>(out var col)) col.enabled = false;
            if (TryGetComponent<Rigidbody2D>(out var rb)) rb.simulated = false;

            StartCoroutine(DissolveRoutine());
        }

        /*private IEnumerator DissolveRoutine()
        {
            float elapsed = 0f;
            MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

            while (elapsed < m_DissolveDuration)
            {
                elapsed += Time.deltaTime;
                float ratio = elapsed / m_DissolveDuration;

                _sprite.GetPropertyBlock(propBlock);
                propBlock.SetFloat(DissolveAmountProp, ratio);
                _sprite.SetPropertyBlock(propBlock);

                yield return null;
            }

            if (m_DestroyOnComplete)
                Destroy(gameObject);
        }*/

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
                propBlock.SetFloat(DissolveAmountProp, ratio);
                _sprite.SetPropertyBlock(propBlock);

                Debug.Log($"Disolviendo... Tiempo: {elapsed:F2} | Ratio: {ratio:F2}");

                yield return null;
            }

            Debug.Log("<color=red>Disolución terminada. Destruyendo objeto.</color>");
            if (m_DestroyOnComplete)
                Destroy(gameObject);
        }
        #endregion

        #region Event Methods
        #endregion
    }
}
