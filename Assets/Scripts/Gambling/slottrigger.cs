using UnityEngine;
using UnityEngine.InputSystem;

public class SlotTrigger : MonoBehaviour
{
    [SerializeField] private SlotMinigame slotMinigame;

    private bool playerNearby;

    private void Update()
    {
        if (playerNearby &&
            slotMinigame != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            slotMinigame.OpenMinigame();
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