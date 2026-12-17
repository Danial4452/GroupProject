using UnityEngine;

public class BuffShop : MonoBehaviour
{
    [SerializeField] private int winChanceCost = 40;
    [SerializeField] private float winChanceStep = 0.15f;

    [SerializeField] private int multiplierCost = 50;
    [SerializeField] private float multiplierStep = 0.25f;

    [SerializeField] private int insuranceCost = 45;
    [SerializeField] private float insuranceRefund = 0.5f;

    public void BuyWinChanceBuff()
    {
        if (WalletManager.Instance != null && WalletManager.Instance.TrySpend(winChanceCost))
        {
            WalletManager.Instance.ApplyWinBuff(winChanceStep);
            Debug.Log($"Куплен бафф шанса (+{winChanceStep * 100}%). Баланс: ${WalletManager.Instance.Balance}");
        }
    }

    public void BuyMultiplierBuff()
    {
        if (WalletManager.Instance != null && WalletManager.Instance.TrySpend(multiplierCost))
        {
            WalletManager.Instance.ApplyMultiplierBuff(multiplierStep);
            Debug.Log($"Куплен бафф множителя (+{multiplierStep}x). Баланс: ${WalletManager.Instance.Balance}");
        }
    }

    public void BuyInsuranceBuff()
    {
        if (WalletManager.Instance != null && WalletManager.Instance.TrySpend(insuranceCost))
        {
            WalletManager.Instance.ApplyInsuranceBuff(insuranceRefund);
            Debug.Log($"Куплена страховка ({insuranceRefund * 100}% возврата). Баланс: ${WalletManager.Instance.Balance}");
        }
    }
}