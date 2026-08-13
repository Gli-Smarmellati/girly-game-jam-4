using UnityEngine;
using UnityEngine.Playables;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    public class DelegatePlayableAsset : PlayableAsset {
        #region Public Variables
        [SerializeField] private float m_startWeight;
        [SerializeField] private float m_endWeight = 1;
        #endregion

        #region Overrides
        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) {
            var playable = ScriptPlayable<DelegatePlayableBehaviour>.Create(graph);
            var behaviour = playable.GetBehaviour();
            behaviour.interpolation = new(m_startWeight, m_endWeight);
            return playable;
        }
        #endregion

        #region Public Methods
        public float GetDeltaValue() => m_endWeight + m_startWeight;
        public float GetStartValue() => m_startWeight;
        public float GetEndValue() => m_endWeight;
        #endregion
    }
}