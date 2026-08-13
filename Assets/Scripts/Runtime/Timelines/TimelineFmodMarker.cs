using UnityEngine;
using UnityEngine.Timeline;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    public class TimelineFmodMarker : Marker {
        #region Public Variables
        [field: SerializeField] public string FmodParameterName { get; private set; }
        [field: SerializeField] public int FmodParameterValue { get; private set; }
        #endregion
    }
}