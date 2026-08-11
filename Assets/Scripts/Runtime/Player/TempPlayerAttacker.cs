using Runtime.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Runtime.Player
{
    [AddComponentMenu("Temp/Player/Player Attacker (Temp)")]
    [RequireComponent(typeof(PlayerContext))]
    public class TempPlayerAttacker : MonoBehaviour
    {
        private PlayerContext _context;

        private void Awake()
        {
            _context = GetComponent<PlayerContext>();
        }

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                _context.PlayerAnimation.PlaySwordSwing();
            }
        }
    }
}