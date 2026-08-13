using Runtime.Core;
using SmartUI.Runtime.UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Pause Menu Controller (UI)")]
    public class UiPauseMenuController : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private UiPage m_PausePage;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            GameManager.OnGameStateChanged += OnGameStateChanged;

            m_PausePage.Hide(false);
            m_PausePage.OnStateChanged += OnPageStateChanged;
        }

        protected override void OnDisable()
        {
            GameManager.OnGameStateChanged -= OnGameStateChanged;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Paused)
                m_PausePage.Show();
            else
                m_PausePage.Hide();
        }

        private void OnPageStateChanged(bool isVisible)
        {
            if (isVisible)
                return;

            GameManager.Singleton.ResumeGame();
        }
        #endregion
    }
}