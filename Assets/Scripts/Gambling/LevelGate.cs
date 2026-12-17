using UnityEngine;
using UnityEngine.Events;

public class LevelGate : MonoBehaviour
{
    [SerializeField] private string levelId = "lv1";
    [SerializeField] private int requiredBalance; // например 0 для lv1, 300 для lv2
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private bool autoTriggerOnEnter = true;

    public UnityEvent OnLevelUnlocked;
    public UnityEvent OnLevelLocked;

    private bool playerInside;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponent<Behaviour>() == null)
        {
            return;
        }

        playerInside = true;
        if (autoTriggerOnEnter)
        {
            TryEnterLevel();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<Behaviour>() != null)
        {
            playerInside = false;
        }
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(interactKey))
        {
            TryEnterLevel();
        }
    }

    public bool IsUnlocked()
    {
        int currentBalance = WalletManager.Instance != null ? WalletManager.Instance.Balance : 0;
        return currentBalance >= requiredBalance;
    }

    public void TryEnterLevel()
    {
        if (!IsUnlocked())
        {
            OnLevelLocked?.Invoke();
            Debug.Log($"[{levelId}] Недостаточно средств. Нужно: ${requiredBalance}");
            return;
        }

        OnLevelUnlocked?.Invoke();
        Debug.Log($"[{levelId}] Доступ открыт!");
    }
}