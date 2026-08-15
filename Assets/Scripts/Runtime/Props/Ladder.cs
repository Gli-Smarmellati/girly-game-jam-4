using Izinspector.Runtime.PropertyAttributes;
using UnityEngine;

namespace Runtime.Props
{
    public class Ladder : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField, EnumOptions(new[]{ "Ground", "Grass", "Chain", "Ladder", "Concrete" })] private string m_materialType = "Ground";
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!gameObject.CompareTag("Ladder"))
                gameObject.tag = "Ladder";
        }
        #endregion

        #region Public Methods
        public string GetMaterial() => m_materialType;
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}