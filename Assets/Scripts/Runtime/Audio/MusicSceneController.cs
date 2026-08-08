using UnityEngine;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Music Scene Controller")]
    public class MusicSceneController : MonoBehaviour
    {
        #region Public Variables
        [Tooltip("Choose the state for current scene")]
        [SerializeField] private MusicState m_MusicState;
        #endregion

        #region Behaviour Callbacks
        private void Start() => ManageAudio();
        #endregion
        
        #region Private Methods
        private void ManageAudio() => MusicManager.Singleton?.ManageAudio(m_MusicState);
        #endregion
    }
}