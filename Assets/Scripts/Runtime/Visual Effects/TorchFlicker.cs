using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Visual Effects/Torch Flicker")]
    [RequireComponent(typeof(Light2D))]
    public class TorchFlicker : MonoBehaviour
    {
        #region Public Variables
        #endregion

        #region Private Variables
        [Header("References")]
        [SerializeField] private Light2D lightComponent;

        [Header("Intensity Flicker")]
        [SerializeField] private bool flickerIntensity = true;
        [SerializeField] private float baseIntensity = 1.2f;
        [SerializeField] private float intensityVariation = 0.25f;
        [SerializeField] private float intensitySpeed = 8f;

        [Header("Radius Flicker")]
        [SerializeField] private bool flickerRadius = true;
        [SerializeField] private float baseOuterRadius = 3.5f;
        [SerializeField] private float radiusVariation = 0.2f;
        [SerializeField] private float radiusSpeed = 5f;

        private float _noiseSeed;
        #endregion

        #region Properties
        public bool IsFlickering { get; private set; } = true;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (lightComponent == null)
            {
                lightComponent = GetComponent<Light2D>();
            }

            _noiseSeed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (!IsFlickering || lightComponent == null || !lightComponent.enabled)
                return;

            ApplyFlicker();
        }
        #endregion

        #region Public Methods
        public void SetFlickeringState(bool isFlickering)
        {
            IsFlickering = isFlickering;
        }

        public void SetBaseIntensity(float value) => baseIntensity = value;
        #endregion

        #region Private Methods
        private void ApplyFlicker()
        {
            float time = Time.time;

            if (flickerIntensity)
            {
                float noise = Mathf.PerlinNoise(_noiseSeed + time * intensitySpeed, 0f);
                lightComponent.intensity = baseIntensity + (noise - 0.5f) * 2f * intensityVariation;
            }

            if (flickerRadius)
            {
                float noise = Mathf.PerlinNoise(0f, _noiseSeed + time * radiusSpeed);
                lightComponent.pointLightOuterRadius = baseOuterRadius + (noise - 0.5f) * 2f * radiusVariation;
            }
        }
        #endregion

        #region Event Methods
        #endregion
    }
}
