using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.Props
{
    [AddComponentMenu("Props/Spider Web")]
    public class SpiderWeb : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Animator m_Animator;

        [Header("Settings")]
        [SerializeField, Tag] private string m_Tag;
        #endregion

        #region Private Variables
        private static readonly int AnimProp_Hang = Animator.StringToHash("Hang");
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Animator ??= GetComponent<Animator>();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(m_Tag))
                return;

            m_Animator.SetBool(AnimProp_Hang, true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag(m_Tag))
                return;

            m_Animator.SetBool(AnimProp_Hang, false);
        }
        #endregion
    }
}