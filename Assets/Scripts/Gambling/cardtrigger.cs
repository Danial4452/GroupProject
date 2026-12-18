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
            !GameplayLocks.Blocked &&
            GameplayInput.InteractPressed())
        {
            cardMinigame.OpenMinigame();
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
