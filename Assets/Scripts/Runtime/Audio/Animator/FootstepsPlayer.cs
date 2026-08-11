using FMODUnity;
using UnityEngine;
using FMOD.Studio;
using Izinspector.Runtime.PropertyAttributes;

namespace Runtime.Audio
{
    [AddComponentMenu("Audio/Footsteps Player")]
    public class FootstepsPlayer : MonoBehaviour
    {
        #region Constants
        private const string k_GroundTypeParameterName = "GroundType";
        #endregion

        #region Public Variables
        [SerializeField] private EventReference m_FootstepsSound;
        [SerializeField, EnumOptions(new[]{ "Ground", "Grass", "Chain", "Ladder", "Concrete" })] private string m_DefaultGroundType = "Ground";
        #endregion

        #region Private Variables
        private EventInstance _event;

        private string _groundType;
        #endregion

        #region Behaviour Callbacks
        private void Awake() => _groundType = m_DefaultGroundType;
        #endregion

        #region Public Methods
        public void ChangeGroundType(string typeId) => _groundType = typeId;

        public void PlayFootstep()
        {
            _event = RuntimeManager.CreateInstance(m_FootstepsSound);
            _event.setParameterByNameWithLabel(k_GroundTypeParameterName, _groundType);
            _event.set3DAttributes(transform.position.To3DAttributes());
            _event.start();
            _event.release();
        }
        #endregion
    }
}