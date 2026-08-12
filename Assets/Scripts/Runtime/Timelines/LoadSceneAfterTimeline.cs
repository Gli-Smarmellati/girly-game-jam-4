using System.Collections;
using Izinspector.Runtime.Types;
using SmartUI.Runtime.UI;
using UnityEngine;
using UnityEngine.Playables;

namespace ThirtyFivePlus.Timeline.Runtime.Animations {
    public class LoadSceneAfterTimeline : MonoBehaviour {
        #region Public Variables
        [SerializeField] private PlayableDirector m_Director;
        [SerializeField] private SceneReference m_SceneReference;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() {
            m_Director ??= GetComponent<PlayableDirector>();
            if (m_Director)
                m_Director.playOnAwake = false;
        }

        private IEnumerator Start() {
            m_Director.time = 0.0001f;
            m_Director.Evaluate();
            yield return new WaitForSeconds(2f);
            m_Director.stopped += OnTimelineStopped;
            m_Director.Play();
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnTimelineStopped(PlayableDirector _) => UiLoadingScreen.Singleton.TryLoadScenes(m_SceneReference);
        #endregion
    }
}