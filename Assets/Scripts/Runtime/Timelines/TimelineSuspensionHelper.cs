using FMODUnity;
using UnityEngine;
using UnityEngine.Playables;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    [RequireComponent(typeof(PlayableDirector))]
    public class TimelineSuspensionHelper : MonoBehaviour {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayableDirector m_PlayableDirector;
        [SerializeField] private GameObject m_HintObject;

        [SerializeField] private EventReference m_popSound;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_PlayableDirector = GetComponent<PlayableDirector>();

        private void Awake() => m_HintObject.SetActive(false);
        #endregion

        #region Public Methods
        public void PopBubble() => RuntimeManager.PlayOneShot(m_popSound);

        public void StopTimeline() {
            m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
            m_HintObject.SetActive(true);
        }

        public void ResumeTimeline() {
            m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
            m_PlayableDirector.Resume();
            m_HintObject.SetActive(false);
        }

        public void SkipTimeline() {
            m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
            m_PlayableDirector.time = m_PlayableDirector.duration;
            m_PlayableDirector.Evaluate();
            m_PlayableDirector.Stop();
        }
        #endregion
    }
}