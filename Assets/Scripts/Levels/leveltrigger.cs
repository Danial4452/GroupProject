using UnityEngine;
using UnityEngine.InputSystem;

public class LevelTrigger : MonoBehaviour
{
    public GameObject levelPanel;
    [SerializeField] private GamblingUiController gamblingUi;
    [SerializeField] private GameSaveManager saveManager;

    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && !GameplayLocks.Blocked && GameplayInput.InteractPressed())
        {
            OpenLevel();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNearby = true;
            InteractPrompt.Report(this, true);
            Debug.Log("Press E to Play");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            playerNearby = false;
            InteractPrompt.Clear(this);
        }
    }

    void OpenLevel()
    {
        Debug.Log("LEVEL 1 STARTED!");

        SaveProgress();

        if (levelPanel != null)
            levelPanel.SetActive(true);

        if (gamblingUi != null)
        {
            gamblingUi.OpenMinigame();
        }
        else
        {
            Debug.LogWarning("gamblingUi не привязан на lv1trigger!");
        }
    }

    private void SaveProgress()
    {
        var manager = saveManager != null ? saveManager : FindFirstObjectByType<GameSaveManager>();
        if (manager != null)
            manager.SaveCurrentProgress();
    }

    private void OnDisable()
    {
        InteractPrompt.Clear(this);
    }
}
