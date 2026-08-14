using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [RequireComponent(typeof(PlayableDirector))]
    public class TimelineFmodHelper : MonoBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayableDirector m_PlayableDirector;

        [Header("Settings")]
        [SerializeField] private EventReference m_MusicEvent;
        #endregion

        #region Private Variables
        private EventInstance _musicEventInstance;

        private readonly List<TimelineFmodMarker> _markers = new();
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_PlayableDirector = GetComponent<PlayableDirector>();

        private void Awake() {
            _musicEventInstance = RuntimeManager.CreateInstance(m_MusicEvent);
            _musicEventInstance.start();

            FetchMarkers();
        }

        private void OnDestroy() {
            _musicEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            _musicEventInstance.release();
        }
        #endregion

        #region Public Methods
        public void AutoSetPhase() {
            var t = m_PlayableDirector.time;
            var m = _markers.Find(m => m.time >= t);
            var result = _musicEventInstance.setParameterByName(m.FmodParameterName, m.FmodParameterValue);
            Debug.Log($"Parameter: {m.FmodParameterName}\nValue: {m.FmodParameterValue}\nResult: {result}\n", this);
        }
        #endregion

        #region Private Methods
        private void FetchMarkers() {
            if (m_PlayableDirector.playableAsset is not TimelineAsset timeline)
                return;

            var markers = timeline.markerTrack?.GetMarkers()?.ToList();
            var timelineMarkers = markers?.OfType<TimelineFmodMarker>().ToList();
            if (timelineMarkers != null)
                _markers.AddRange(timelineMarkers);
        }
        #endregion

        #region Event Methods
        #endregion
    }
}