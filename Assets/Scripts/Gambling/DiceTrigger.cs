using UnityEngine;
using UnityEngine.InputSystem;

public class DiceTrigger : MonoBehaviour
{
    [SerializeField] private DiceMinigame diceMinigame;

    private bool playerNearby;

    private void Update()
    {
        if (playerNearby &&
            diceMinigame != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            diceMinigame.OpenMinigame();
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