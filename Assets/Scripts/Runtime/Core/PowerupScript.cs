using System;
using UnityEngine;

namespace Runtime
{
    public class PowerupScript : MonoBehaviour
    {
        [SerializeField] private GameObject text;
        [SerializeField] private string PowerUpName;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            text.SetActive(true);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player")) return;
            text.SetActive(false);
        }
    }
}
