using System.Collections.Generic;
using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.VisualEffects
{
    [AddComponentMenu("Utility/Trail Ghost (Vfx)")]
    public class VfxTrailGhost : MonoBehaviour
    {
        #region Public Variables
        [Header("Prefabs")]
        [SerializeField] private ParticleSystem m_ParticlePrefab;

        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;

        [Header("Settings")]
        [SerializeField, DesignTimeField] private int m_MaxParticles = 3;
        [SerializeField] private bool m_StartOnAwake;
        #endregion

        #region Private Variables
        private float _nextT;

        private readonly List<ParticleSystem> _effects = new();
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            CreatePool();

            if (m_StartOnAwake)
                Play();
            else
                Stop();
        }

        private void Update()
        {
            if (_nextT > Time.time)
                return;

            // Keep trying until a particle becomes available
            var fx = _effects.Find(p => !p.gameObject.activeSelf);
            if (!fx)
                return;

            _nextT = Time.time + m_ParticlePrefab.main.duration + 0.01f;

            fx.textureSheetAnimation.SetSprite(0, m_SpriteRenderer.sprite);
            var main = fx.main; main.startRotationY = m_SpriteRenderer.flipX ? 180 : 0;

            fx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            fx.gameObject.SetActive(true);
            fx.Play();
        }

        private void OnDisable()
        {
            foreach (var fx in _effects)
            {
                fx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                fx.gameObject.SetActive(false);
            }
        }
        #endregion

        #region Public Methods
        public void Play()
        {
            _nextT = 0f;
            enabled = true;
            Debug.Log("Play\n", this);
        }

        public void Stop()
        {
            enabled = false;
            Debug.Log("Stop\n", this);
        }
        #endregion

        #region Private Methods
        private void CreatePool()
        {
            _effects.Capacity = m_MaxParticles;
            for (var i = 0; i < m_MaxParticles; i++)
            {
                var fx = Instantiate(m_ParticlePrefab, transform);
                fx.gameObject.SetActive(false);
                _effects.Add(fx);
            }
        }
        #endregion

        #region Event Methods
        #endregion
    }
}