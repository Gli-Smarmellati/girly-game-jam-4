using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [System.Serializable]
    public class DelegateMixer : PlayableBehaviour {
        #region Private Variables
        private DelegatePlayableTrack _track;
        private DelegatePlayableBase _target;

        private float _valueBeforeStart;
        #endregion

        #region Overrides
        public override void OnGraphStart(Playable playable) {
            if (!_target)
                return;

            _valueBeforeStart = _target.GetValue();
            _target.SetValue(0);
            _target.SetWeightedTime(0, 0, (float)playable.GetDuration());
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData) {
            _target = playerData as DelegatePlayableBase;
            if (!_target)
                return;

            var t = playable.GetTime();

            var i = -1;
            var clips = _track.GetClips().ToList();
            foreach (var clip in clips) {
                if (clip.start > t)
                    break;

                ++i;

                if (clip.end > t)
                    break;
            }

            if (i < 0) {
                _target.SetValue(0);
                return;
            }

            var weightedT = 0f;
            var prevEndT = 0f;
            var prevWeight = 0f;

            for (var j = 0; j < i; j++) {
                var clip = clips[j];

                if (clip.asset is DelegatePlayableAsset delegatePlayableAsset) {
                    weightedT += prevWeight * ((float)clip.start - prevEndT); // Add the time between clips
                    weightedT += delegatePlayableAsset.GetStartValue() * (float)clip.duration; // Add the time of the clip, weighted
                    prevWeight = delegatePlayableAsset.GetStartValue();
                    // Debug.Log($"Time added up to: {weightedT}\n", _target);
                }

                prevEndT = (float)clip.end;
            }

            var currentPlayable = (ScriptPlayable<DelegatePlayableBehaviour>)playable.GetInput(i);
            SetValues(currentPlayable, (float)clips[i].ToLocalTimeUnbound(t), weightedT);
        }

        public override void OnGraphStop(Playable playable) {
            if (!_target)
                return;

            switch (_track.PostPlaybackState) {
                case ActivationTrack.PostPlaybackState.Revert:
                    _target.SetValue(_valueBeforeStart);
                    _target.SetWeightedTime(0, 0, (float)playable.GetDuration());
                    break;
                case ActivationTrack.PostPlaybackState.Inactive:
                    _target.SetValue(0);
                    _target.SetWeightedTime(0, 0, (float)playable.GetDuration());
                    break;
                case ActivationTrack.PostPlaybackState.Active:
                    _target.SetValue(1);
                    _target.SetWeightedTime(1, 1, (float)playable.GetDuration());
                    break;
                case ActivationTrack.PostPlaybackState.LeaveAsIs:
                    break;
            }
        }
        #endregion

        #region Public Methods
        public void SetTrack(DelegatePlayableTrack track) => _track = track;
        #endregion

        #region Private Methods
        private void SetValues(ScriptPlayable<DelegatePlayableBehaviour> currentPlayable, float time, float weightedTime) {
            if (!currentPlayable.IsValid())
                return;

            var behaviour = currentPlayable.GetBehaviour();

            var duration = (float)currentPlayable.GetDuration();
            var t = time / duration;

            var weight = behaviour.GetInterpolated(t);
            _target.SetValue(weight);

            var startWeight = behaviour.GetStartValue();
            _target.SetWeightedTime(weightedTime + duration * t * startWeight, time, (float)_track.duration);
        }
        #endregion
    }
}