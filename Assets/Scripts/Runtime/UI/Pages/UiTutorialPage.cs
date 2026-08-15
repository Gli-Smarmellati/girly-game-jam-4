using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI.Pages
{
    [AddComponentMenu("UI/Pages/Tutorial Page (UI)")]
    public class UiTutorialPage : UiPage
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private InspectorControllerBase m_Inspector;
        [SerializeField] private UiButton m_ResumeButton;
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            m_Inspector ??= GetComponentInChildren<InspectorControllerBase>();
        }
#endif

        protected override void Awake()
        {
            base.Awake();

            m_ResumeButton.OnClicked += OnResume;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            m_Inspector.RemoveAllControls();
        }
        #endregion

        #region Public Methods
        public void SetInfo(TutorialInfoSO tutorialInfo)
        {
            m_Inspector.RemoveAllControls();

            tutorialInfo.PopulateInspector(in m_Inspector);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnResume(UiButton caller) => Hide(false);
        #endregion
    }
}