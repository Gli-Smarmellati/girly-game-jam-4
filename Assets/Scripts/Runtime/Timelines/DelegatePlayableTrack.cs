using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [TrackBindingType(typeof(DelegatePlayableBase))]
    [TrackClipType(typeof(DelegatePlayableAsset))]
    public class DelegatePlayableTrack : TrackAsset {
        #region Public Variables
        [SerializeField] private ActivationTrack.PostPlaybackState m_postPlaybackState = ActivationTrack.PostPlaybackState.Revert;
        #endregion

        #region Properties
        public ActivationTrack.PostPlaybackState PostPlaybackState => m_postPlaybackState;
        #endregion

        #region Overrides
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) {
            var mixer = ScriptPlayable<DelegateMixer>.Create(graph, inputCount);
            mixer.GetBehaviour().SetTrack(this);
            return mixer;
        }

        private void OnDestroy() { }
        #endregion
    }
}