using FMOD;
using FMODUnity;
using Izinspector.Runtime.Types;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Audio Manager")]
    public class AudioManager : SingletonBehaviour<AudioManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private AudioSettingsSO m_audioSettings;
        #endregion

        #region Behaviour Callbacks
        protected override void OnAwaken()
        {
            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.Main));
            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.Music), Bus.Music);
            SetBusVolume(m_audioSettings.GetDefaultVolumeFor(Bus.SFX), Bus.SFX);
        }
        #endregion

        #region Public Methods
        public bool TryGetBusVolume(Bus busId, out float volume)
        {
            volume = -1;

            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busId}' is not valid\n", this);
                return false;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid() && bus.getVolume(out volume) == RESULT.OK)
                return true;

            if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to get volume\nBus '{busName}' is not valid\n", this);
            return false;
        }

        public void SetBusVolume(float volume, Bus busId = Bus.Main)
        {
            if (!m_audioSettings.TryGetBusName(busId, out var busName))
            {
                if (LogWarning())
                    Debug.LogWarning($"[AUDIO] Failed to change volume\nBus '{busId}' is not valid\n", this);
                return;
            }

            var bus = RuntimeManager.GetBus(busName);
            if (bus.isValid())
                bus.setVolume(Mathf.Clamp01(volume));
            else if (LogWarning())
                Debug.LogWarning($"[AUDIO] Failed to change volume\nBus '{busName}' is not valid\n", this);
        }
        #endregion
    }
}