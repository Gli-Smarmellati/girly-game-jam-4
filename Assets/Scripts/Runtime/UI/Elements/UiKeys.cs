using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Runtime.Core;
using Runtime.Environment;
using Runtime.UI.Feedbacks;
using Tweens;
using UnityEngine.SceneManagement;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Keys (UI)")]
    public class UiKeys : UIBehaviour
    {
        #region Public Variables
        [SerializeField] private List<Image> m_Keys = new();
        #endregion

        #region Private Variables
        private KeysHolder _keysHolder;
        private int _keysRequired;

        private readonly List<IUiFeedback> _feedbacks = new();
        #endregion

        #region Behaviour Callbacks
        protected override void Awake() => _feedbacks.AddRange(GetComponentsInChildren<IUiFeedback>());

        protected override void OnEnable()
        {
            base.OnEnable();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        #endregion

        #region Public Methods
        public void Bind(KeysHolder holder)
        {
            if (_keysHolder)
            {
                _keysHolder.OnKeysChanged -= OnKeysChanged;
                _keysHolder.OnRequestFeedback -= Shake;
            }

            _keysHolder = holder;

            if (_keysHolder)
            {
                _keysHolder.OnKeysChanged += OnKeysChanged;
                _keysHolder.OnRequestFeedback += Shake;
            }

            RefreshDoorRequirements();
        }
        #endregion

        #region Private Methods
        private void RefreshDoorRequirements()
        {
            var doorInScene = FindFirstObjectByType<DoorContext>();
            _keysRequired = doorInScene != null ? doorInScene.keysRequired : m_Keys.Count;

            for (int i = 0; i < m_Keys.Count; i++)
            {
                if (m_Keys[i].transform.parent != null)
                {
                    m_Keys[i].transform.parent.gameObject.SetActive(i < _keysRequired);
                }
                else
                {
                    m_Keys[i].gameObject.SetActive(i < _keysRequired);
                }
            }

            if (_keysHolder != null)
            {
                OnKeysChanged(_keysHolder.KeyCount);
            }
        }
        #endregion

        #region Event Methods
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RefreshDoorRequirements();
        }

        private void OnKeysChanged(int count)
        {
            Debug.Log($"Keys: {count}\n", this);
            for (var i = 0; i < _keysRequired; i++)
            {
                if (i < m_Keys.Count)
                {
                    var step = m_Keys[i];
                    step.enabled = i < count;
                }
            }
        }

        private void Shake() => _feedbacks.ForEach(f => f.PlayFeedback());
        #endregion
    }
}