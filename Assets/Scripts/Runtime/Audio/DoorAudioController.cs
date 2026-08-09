using UnityEngine;
using Runtime.Environment;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Door Audio Controller")]
    [RequireComponent(typeof(AudioSource))]
    public class DoorAudioController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private DoorContext m_DoorContext;
        [SerializeField] private AudioSource m_AudioSource;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip m_KeyInsertedClip;
        [SerializeField] private AudioClip m_DoorOpenedClip;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (!m_AudioSource)
                m_AudioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnKeyInserted += HandleKeyInserted;
                m_DoorContext.OnDoorOpened += HandleDoorOpened;
            }
        }

        private void OnDisable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnKeyInserted -= HandleKeyInserted;
                m_DoorContext.OnDoorOpened -= HandleDoorOpened;
            }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void HandleKeyInserted(int keysInserted)
        {
            if (m_KeyInsertedClip)
            {
                m_AudioSource.PlayOneShot(m_KeyInsertedClip);
            }
        }

        private void HandleDoorOpened()
        {
            if (m_DoorOpenedClip)
            {
                m_AudioSource.PlayOneShot(m_DoorOpenedClip);
            }
        }
        #endregion
    }
}