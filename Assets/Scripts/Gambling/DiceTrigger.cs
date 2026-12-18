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
            !GameplayLocks.Blocked &&
            GameplayInput.InteractPressed())
        {
            diceMinigame.OpenMinigame();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            InteractPrompt.Report(this, true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            InteractPrompt.Clear(this);
        }
    }

    private void OnDisable() => InteractPrompt.Clear(this);
}
