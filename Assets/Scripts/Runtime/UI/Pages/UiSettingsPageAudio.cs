using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI.Pages {
    [AddComponentMenu("UI/Settings/Audio Settings Page (UI)")]
    public class UiSettingsPageAudio : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiSlider m_MainVolumeSlider;
        [SerializeField] private UiSlider m_MusicVolumeSlider;
        [SerializeField] private UiSlider m_SfxVolumeSlider;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            m_MainVolumeSlider.OnValueChanged += OnMainVolumeChanged;
            m_MusicVolumeSlider.OnValueChanged += OnMusicVolumeChanged;
            m_SfxVolumeSlider.OnValueChanged += OnSfxVolumeChanged;

            // TODO - Attach the audio settings to the manager
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // m_MainVolumeSlider.SetValueSilently(AudioManager.Singleton.GetBusVolume(Bus.Main));
            // m_MusicVolumeSlider.SetValueSilently(AudioManager.Singleton.GetBusVolume(Bus.Music));
            // m_SfxVolumeSlider.SetValueSilently(AudioManager.Singleton.GetBusVolume(Bus.SFX));
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnMainVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            // AudioManager.Singleton.SetBusVolume(value, Bus.Main);
        }

        private void OnMusicVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            // AudioManager.Singleton.SetBusVolume(value, Bus.Music);
        }

        private void OnSfxVolumeChanged(UiSlider caller, float value, bool silent)
        {
            if (silent)
                return;

            // AudioManager.Singleton.SetBusVolume(value, Bus.SFX);
        }
        #endregion
    }
}