using UnityEngine;

namespace Runtime.Props
{
    [CreateAssetMenu(menuName = "Data/Weapon", fileName = "New Weapon", order = 0)]
    public class WeaponSO : ScriptableObject
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private int m_AnimatorIndex;
        #endregion

        #region Public Methods
        public int GetAnimatorIndex() => m_AnimatorIndex;
        #endregion
    }
}