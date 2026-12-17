using TMPro;
using UnityEngine;

public class OverworldBalanceHud : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private GameObject rpsPanel;
    [SerializeField] private string prefix = "Balance: $";

    private WalletManager _wallet;

    private void OnEnable()
    {
        _wallet = FindFirstObjectByType<WalletManager>();
        if (_wallet != null)
        {
            _wallet.OnBalanceChanged += HandleBalanceChanged;
            HandleBalanceChanged(_wallet.Balance);
        }
    }

    private void OnDisable()
    {
        if (_wallet != null)
        {
            _wallet.OnBalanceChanged -= HandleBalanceChanged;
        }
    }

    private void Update()
    {
        if (balanceText == null) return;

        bool isRpsOpen = rpsPanel != null && rpsPanel.activeInHierarchy;
        balanceText.gameObject.SetActive(!isRpsOpen);
    }

    private void HandleBalanceChanged(int newBalance)
    {
        if (balanceText != null)
        {
            balanceText.text = $"{prefix}{newBalance}";
        }
    }
}