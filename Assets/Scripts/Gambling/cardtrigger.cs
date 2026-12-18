using UnityEngine;
using UnityEngine.InputSystem;

public class CardTrigger : MonoBehaviour
{
    [SerializeField] private CardMinigame cardMinigame;

    private bool playerNearby;

    private void Update()
    {
        if (playerNearby &&
            cardMinigame != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            cardMinigame.OpenMinigame();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}