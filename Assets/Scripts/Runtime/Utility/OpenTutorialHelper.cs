using Runtime.Core;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Open Tutorial Helper")]
    public class OpenTutorialHelper : MonoBehaviour
    {
        #region Public Variables
        [SerializeField] private TutorialInfoSO m_Tutorial;
        #endregion

        #region Public Methods
        public void Open() => GameManager.Singleton.RequestTutorial(m_Tutorial);
        #endregion
    }
}