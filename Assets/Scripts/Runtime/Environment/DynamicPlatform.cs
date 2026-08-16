using System.Collections;
using FMODUnity;
using FMOD.Studio;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Dynamic Platform")]
    public class DynamicPlatform : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Rigidbody2D m_Rigidbody;

        [Header("Settings")]
        [SerializeField] private bool m_DefaultIsOutset;
        [SerializeField] private Vector2 m_RestPosition;
        [SerializeField] private Vector2 m_OutsetPosition;
        [SerializeField] private float m_AnimationTime = 2f;

        [Space]
        [SerializeField] private EventReference m_MovingEvent;
        #endregion

        #region Private Variables
        // private EventInstance _evtInstance;

        private Coroutine _coroutine;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Rigidbody ??= GetComponentInChildren<Rigidbody2D>();

        private void Awake()
        {
            var startPos = transform.TransformPoint(m_DefaultIsOutset ? m_OutsetPosition : m_RestPosition);
            m_Rigidbody.MovePosition(startPos);
        }
        #endregion

        #region Public Methods
        public void SetPosition(bool outset)
        {
            if (_coroutine != null)
            {
                // _evtInstance.stop(STOP_MODE.IMMEDIATE);
                StopCoroutine(_coroutine);
            }

            _coroutine = StartCoroutine(SetPositionCoroutine(outset));
        }
        #endregion

        #region Private Methods
        private IEnumerator SetPositionCoroutine(bool outset)
        {
            var startPos = m_Rigidbody.position;
            var endPos = transform.TransformPoint(outset ? m_OutsetPosition : m_RestPosition);

            if (!m_MovingEvent.IsNull)
            {
                var evtInstance = RuntimeManager.CreateInstance(m_MovingEvent);
                evtInstance.set3DAttributes(m_Rigidbody.transform.To3DAttributes());
                evtInstance.start();
                evtInstance.release();
            }

            var t = 0f;
            while (t < m_AnimationTime)
            {
                t += Time.deltaTime;
                var targetPos = Vector2.Lerp(startPos, endPos, t / m_AnimationTime);
                m_Rigidbody.MovePosition(targetPos);
                yield return null;
            }

            m_Rigidbody.position = endPos;
            /*if (_evtInstance.isValid())
                _evtInstance.stop(STOP_MODE.IMMEDIATE);*/
        }
        #endregion
    }
}