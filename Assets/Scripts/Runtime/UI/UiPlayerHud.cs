using Runtime.Core;
using Runtime.UI.Elements;
using SmartUI.Runtime.Core;
using UnityEngine;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Player HUD (UI)")]
    public class UiPlayerHud : UISingleton<UiPlayerHud>
    {
        #region Public Variables
        [SerializeField] private UiHealthStepped m_PlayerHealth;
        [SerializeField] private UiKeys m_PlayerKeys;
        [SerializeField] private UiHealthVignette m_HealthVignette;
        [SerializeField] private UiHealthPixelVignette m_HealthPixelVignette;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Start()
        {
            var player = GameManager.Singleton.GetPlayer();
            m_PlayerHealth.Bind(player.Health);
            m_PlayerKeys.Bind(player.Keys);
            m_HealthVignette?.Bind(player.Health);
            m_HealthPixelVignette?.Bind(player.Health);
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