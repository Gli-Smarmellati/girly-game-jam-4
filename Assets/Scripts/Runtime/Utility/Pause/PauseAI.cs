using Components;
using Runtime.Core;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Utility.Pause
{
    [AddComponentMenu("Utility/Pause/Pause AI")]
    public class PauseAI : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private MachineExecutor m_MachineExecutor;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            if (!m_MachineExecutor)
                m_MachineExecutor = GetComponent<MachineExecutor>();
        }

        private void Awake() => GameManager.OnGameStateChanged += OnGameStateChanged;

        private void OnDestroy() => GameManager.OnGameStateChanged -= OnGameStateChanged;
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState gameState, TutorialInfoSO tutorial)
        {
            m_MachineExecutor.enabled = gameState switch
            {
                GameState.Paused or GameState.Tutorial => false,
                GameState.Playing => true,
                _ => m_MachineExecutor.enabled
            };
        }
        #endregion
    }
}