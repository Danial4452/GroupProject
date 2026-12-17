using TMPro;
using UnityEngine;

public class WalletUI : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;

    private void LateUpdate()
    {
        if (WalletManager.Instance != null && balanceText != null)
        {
            balanceText.text =
                $"BALANCE: ${WalletManager.Instance.Balance}";
        }
    }
}