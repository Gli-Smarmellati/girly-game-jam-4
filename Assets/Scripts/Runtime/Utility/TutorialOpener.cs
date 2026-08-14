using System;
using Runtime.Core;
using Runtime.Player;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Utility
{
    using PlayerInt = IInteractWithContext<PlayerContext>;

    [AddComponentMenu("Utility/Tutorial Opener")]
    public class TutorialOpener : MonoBehaviour, PlayerInt
    {
        #region Public Variables
        [Header("Reference")]
        [SerializeField] private GameObject m_Highlight;

        [Header("Settings")]
        [SerializeField] private TutorialInfoSO m_Tutorial;

        public event Action<PlayerInt> OnVanish;
        #endregion

        #region Behaviour Callbacks
        private void OnDisable() => OnVanish?.Invoke(this);
        #endregion

        #region Overrides
        public void Interact(PlayerContext context) => GameManager.Singleton.RequestTutorial(m_Tutorial);

        public void Focus() => m_Highlight.SetActive(true);
        public void Unfocus() => m_Highlight.SetActive(false);
        #endregion
    }
}