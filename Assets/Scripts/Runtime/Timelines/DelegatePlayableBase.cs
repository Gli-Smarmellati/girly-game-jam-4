using UnityEngine;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    public abstract class DelegatePlayableBase : MonoBehaviour {
        #region Public Methods
        public abstract float GetValue();
        public abstract void SetValue(float evt);
        public virtual void SetWeightedTime(float value, float time, float duration) {}
        #endregion
    }
}