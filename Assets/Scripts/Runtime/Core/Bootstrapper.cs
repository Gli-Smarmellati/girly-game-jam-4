using System.Collections;
using Izinspector.Runtime.Types;
using SmartUI.Runtime.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runtime.Core
{
    [AddComponentMenu("Runtime/Core/Bootstrapper")]
    public class Bootstrapper : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private SceneReference m_SceneToLoadNext;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private IEnumerator Start() {
            yield return null;

            // TODO - Initialize or load data

            SceneManager.LoadScene(m_SceneToLoadNext);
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