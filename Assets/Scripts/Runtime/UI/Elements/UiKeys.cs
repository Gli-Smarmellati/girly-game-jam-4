using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Runtime.Core;

namespace Runtime.UI.Elements {
    [AddComponentMenu("UI/Elements/Keys (UI)")]
    public class UiKeys : UIBehaviour
    {
        #region Public Variables
        [SerializeField] private List<Image> m_Keys = new();
        #endregion

        #region Private Variables
        private KeysHolder _keysHolder;
        #endregion

        #region Public Methods
        public void Bind(KeysHolder holder)
        {
            if (_keysHolder)
                _keysHolder.OnKeysChanged -= OnKeysChanged;
            _keysHolder = holder;

            _keysHolder.OnKeysChanged += OnKeysChanged;
            OnKeysChanged(_keysHolder.KeyCount);
        }
        #endregion

        #region Event Methods
        private void OnKeysChanged(int count)
        {
            Debug.Log($"Keys: {count}\n", this);
            for (var i = 0; i < m_Keys.Count; i++)
            {
                var step = m_Keys[i];
                step.enabled = i >= count;
            }
        }
        #endregion
    }
}