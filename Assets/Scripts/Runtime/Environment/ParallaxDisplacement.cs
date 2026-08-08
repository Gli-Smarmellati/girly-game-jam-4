using UnityEngine;

namespace Runtime.Environment
{
    [AddComponentMenu("Environment/Parallax Displacement")]
    public class ParallaxDisplacement : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Transform m_CameraTransform;

        [Header("Settings")]
        [SerializeField] private float m_ParallaxWeightX = 2f;
        [SerializeField] private float m_ParallaxWeightY;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Start()
        {
            if (!m_CameraTransform)
                m_CameraTransform = Camera.main?.transform;

            if (m_CameraTransform)
                return;

            Debug.LogWarning("Parallax Displacer couldn't initialize\nNo camera found!\n", this);
            enabled = false;
        }

        private void Update()
        {
            if (!m_CameraTransform)
                return;

            var cameraPosition = m_CameraTransform.position;
            var parallaxOffsetX = cameraPosition.x * m_ParallaxWeightX;
            var parallaxOffsetY = cameraPosition.y * m_ParallaxWeightY;

            transform.position = new Vector3(parallaxOffsetX, parallaxOffsetY, transform.position.z);
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}