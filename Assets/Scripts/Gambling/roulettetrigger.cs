using UnityEngine;
using UnityEngine.InputSystem;

public class RouletteTrigger : MonoBehaviour
{
    [SerializeField] private GameObject roulettePanel;

    private bool playerInRange;

    private void Update()
    {
        if (playerInRange &&
            roulettePanel != null &&
            !GameplayLocks.Blocked &&
            GameplayInput.InteractPressed())
        {
            roulettePanel.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            InteractPrompt.Report(this, true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            InteractPrompt.Clear(this);
        }
    }

    private void OnDisable() => InteractPrompt.Clear(this);
}
