using System.Collections;
using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Obscured Area")]
    [RequireComponent(typeof(BoxCollider2D))]
    public class ObscuredArea : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;

        [Header("Settings")]
        [SerializeField] private Color m_ObscuredColor = Color.black;
        [SerializeField] private float m_FadeInTime = 0.25f;
        [SerializeField] private float m_FadeOutTime = 0.25f;

        [Space]
        [SerializeField, Tag] private string m_TagCompare = "Player";
        #endregion

        #region Private Variables
        private Coroutine _fadeCoroutine;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_SpriteRenderer ??= GetComponent<SpriteRenderer>();

            if (TryGetComponent(out BoxCollider2D boxCollider))
                boxCollider.isTrigger = true;
        }

        private void Awake() => m_SpriteRenderer.color = m_ObscuredColor;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(m_TagCompare))
                return;

            if (_fadeCoroutine != null)
                StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = StartCoroutine(FadeCoroutine(false));
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag(m_TagCompare))
                return;

            if (_fadeCoroutine != null)
                StopCoroutine(_fadeCoroutine);

            _fadeCoroutine = StartCoroutine(FadeCoroutine(true));
        }
        #endregion

        #region Private Methods
        private IEnumerator FadeCoroutine(bool isFadeIn)
        {
            var startColor = m_SpriteRenderer.color;
            var targetColor = isFadeIn ? m_ObscuredColor : Color.clear;
            var fadeTime = isFadeIn ? m_FadeInTime : m_FadeOutTime;

            var t = 0f;
            while (t < fadeTime) {
                t += Time.deltaTime;
                m_SpriteRenderer.color = Color.Lerp(startColor, targetColor, t / fadeTime);
                yield return null;
            }

            m_SpriteRenderer.color = targetColor;
            _fadeCoroutine = null;
        }
        #endregion
    }
}