using FMODUnity;
using UnityEngine;
using Runtime.Environment;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Door Audio Controller")]
    public class DoorAudioController : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private DoorContext m_DoorContext;

        [Header("Audio Clips")]
        [SerializeField] private EventReference m_KeyInsertedSound;
        [SerializeField] private EventReference m_DoorOpenedSound;
        #endregion

        #region Behaviour Callbacks
        private void OnEnable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnDoorUnlocked += HandleDoorUnlocked;
                m_DoorContext.OnDoorOpened += HandleDoorOpened;
            }
        }

        private void OnDisable()
        {
            if (m_DoorContext)
            {
                m_DoorContext.OnDoorUnlocked -= HandleDoorUnlocked;
                m_DoorContext.OnDoorOpened -= HandleDoorOpened;
            }
        }
        #endregion

        #region Event Methods
        private void HandleDoorUnlocked()
        {
            if (m_DoorUnlockedClip)
            {
                m_AudioSource.PlayOneShot(m_DoorUnlockedClip);
            }
        }
        private void HandleDoorOpened()
        {
            if (!m_DoorOpenedSound.IsNull)
                RuntimeManager.PlayOneShot(m_DoorOpenedSound);
        }
        #endregion
    }
}