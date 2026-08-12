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
        [Header("Prefabs")]
        [SerializeField] private UiKeyRepresentation m_KeyRepresentationPrefab;

        [Header("References")]
        [SerializeField] private RectTransform m_Container;
        #endregion

        #region Private Variables
        private KeysHolder _keysHolder;

        private readonly List<UiKeyRepresentation> _keys = new();
        private readonly List<IUiFeedback> _feedbacks = new();
        #endregion

        #region Behaviour Callbacks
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

            Refresh();
        }
        #endregion

        #region Private Methods
        private void Refresh()
        {
            var door = GameManager.Singleton.GetDoor();
            if (!door)
                return;

            var delta = _keys.Count - door.keysRequired;
            switch (delta) {
                case > 0:
                    for (var i = 0; i < delta; i++)
                        _keys.RemoveAt(0);
                    break;
                case < 0:
                    for (var i = 0; i < -delta; i++)
                    {
                        var k = Instantiate(m_KeyRepresentationPrefab, m_Container);
                        _keys.Add(k);
                    }
                    break;
            }

            _feedbacks.Clear();
            _feedbacks.AddRange(GetComponentsInChildren<IUiFeedback>());

            OnKeysChanged(_keysHolder?.KeyCount ?? 0);
        }
        #endregion

        #region Event Methods
        private void OnKeysChanged(int count)
        {
            Debug.Log($"Keys: {count}\n", this);
            for (var i = 0; i < _keys.Count; i++)
                _keys[i].SetIsOwned(i < count);
        }

        private void Shake()
        {
            for (var i = 0; i < _feedbacks.Count; i++)
            {
                var f = _feedbacks[i];
                f.PlayFeedback(i * 0.1f);
            }
        }
        #endregion
    }
}