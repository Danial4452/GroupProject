using System;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager Instance { get; private set; }

    [SerializeField] private int startingBalance = 100;
    [SerializeField] private float winChanceBonus; // например 0.15f (+15% к шансу победы)
    [SerializeField] private float payoutMultiplierBonus; // например 0.25f (+25% к выплате)
    [SerializeField] private float lossRefundRatio; // например 0.5f (возврат 50% ставки при проигрыше)

    public int Balance { get; private set; }
    public float WinChanceBonus => winChanceBonus;
    public float PayoutMultiplierBonus => payoutMultiplierBonus;
    public float LossRefundRatio => lossRefundRatio;

    public event Action<int> OnBalanceChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Balance = startingBalance;
    }

    private void Start()
    {
        OnBalanceChanged?.Invoke(Balance);
    }

    public bool CanAfford(int amount)
    {
        return amount > 0 && Balance >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (!CanAfford(amount))
        {
            return false;
        }

        Balance -= amount;
        OnBalanceChanged?.Invoke(Balance);
        return true;
    }

    public void AddFunds(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Balance += amount;
        OnBalanceChanged?.Invoke(Balance);
    }

    public void ApplyWinBuff(float bonusChance)
    {
        winChanceBonus = Mathf.Clamp(winChanceBonus + bonusChance, 0f, 0.45f);
    }

    public void ApplyMultiplierBuff(float bonusMultiplier)
    {
        payoutMultiplierBonus = Mathf.Max(0f, payoutMultiplierBonus + bonusMultiplier);
    }

    public void ApplyInsuranceBuff(float refundRatio)
    {
        lossRefundRatio = Mathf.Clamp01(Mathf.Max(lossRefundRatio, refundRatio));
    }
}