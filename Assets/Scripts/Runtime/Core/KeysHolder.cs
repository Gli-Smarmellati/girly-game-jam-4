using System;
using UnityEngine;

namespace Runtime.Core
{
    [AddComponentMenu("Core/Keys Holder")]
    public class KeysHolder : MonoBehaviour
    {
        #region Public Variables
        public event Action<int> OnKeysChanged;
        public event Action OnRequestFeedback;
        public int KeyCount { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Public Methods
        public void AddKey(int amount = 1)
        {
            KeyCount += amount;
            OnKeysChanged?.Invoke(KeyCount);
        }

        public bool UseKey(int amount = 1)
        {
            if (KeyCount < amount) return false;

            KeyCount -= amount;
            OnKeysChanged?.Invoke(KeyCount);

            return true;
        }

        public void Shake() => OnRequestFeedback?.Invoke();
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}