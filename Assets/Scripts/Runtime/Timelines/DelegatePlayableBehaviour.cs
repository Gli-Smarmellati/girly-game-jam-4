using UnityEngine;
using UnityEngine.Playables;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [System.Serializable]
    public class DelegatePlayableBehaviour : PlayableBehaviour {
        #region Public Variables
        public Vector2 interpolation = new(0, 1);
        #endregion

        #region Public Methods
        public float GetStartValue() => interpolation.x;
        public float GetEndValue() => interpolation.y;

        public float GetInterpolated(float t) => Mathf.Lerp(interpolation.x, interpolation.y, t);
        #endregion
    }
}