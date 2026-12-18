using System;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager Instance { get; private set; }

    private const string BalanceKey = "Wallet_Balance";

    [SerializeField] private int startingBalance = 100;
    [SerializeField] private bool useSavedBalance = false;
    [SerializeField] private float winChanceBonus;
    [SerializeField] private float payoutMultiplierBonus;
    [SerializeField] private float lossRefundRatio;

    public int Balance { get; private set; }
    public float WinChanceBonus => winChanceBonus;
    public float PayoutMultiplierBonus => payoutMultiplierBonus;
    public float LossRefundRatio => lossRefundRatio;

    public event Action<int> OnBalanceChanged;
    public event Action OnBuffsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Balance = useSavedBalance ? PlayerPrefs.GetInt(BalanceKey, startingBalance) : startingBalance;
    }

    private void Start()
    {
        OnBalanceChanged?.Invoke(Balance);
        OnBuffsChanged?.Invoke();
    }

    public bool CanAfford(int amount) => amount > 0 && Balance >= amount;

    public bool TrySpend(int amount)
    {
        if (!CanAfford(amount)) return false;

        Balance -= amount;
        if (useSavedBalance) SaveBalance();
        OnBalanceChanged?.Invoke(Balance);
        return true;
    }

    public void AddFunds(int amount)
    {
        if (amount <= 0) return;

        Balance += amount;
        if (useSavedBalance) SaveBalance();
        OnBalanceChanged?.Invoke(Balance);
    }

    public void ApplyWinBuff(float bonusChance)
    {
        winChanceBonus = Mathf.Clamp(winChanceBonus + bonusChance, 0f, 0.45f);
        OnBuffsChanged?.Invoke();
    }

    public void ApplyMultiplierBuff(float bonusMultiplier)
    {
        payoutMultiplierBonus = Mathf.Max(0f, payoutMultiplierBonus + bonusMultiplier);
        OnBuffsChanged?.Invoke();
    }

    public void ApplyInsuranceBuff(float refundRatio)
    {
        lossRefundRatio = Mathf.Clamp01(Mathf.Max(lossRefundRatio, refundRatio));
        OnBuffsChanged?.Invoke();
    }

    public void ConsumeRoundBuffs()
    {
        if (winChanceBonus <= 0f && payoutMultiplierBonus <= 0f && lossRefundRatio <= 0f) return;

        winChanceBonus = 0f;
        payoutMultiplierBonus = 0f;
        lossRefundRatio = 0f;
        OnBuffsChanged?.Invoke();
    }

    [ContextMenu("Clear Saved Balance")]
    public void ClearSavedBalance()
    {
        PlayerPrefs.DeleteKey(BalanceKey);
        Balance = startingBalance;
        PlayerPrefs.Save();
        OnBalanceChanged?.Invoke(Balance);
    }

    private void SaveBalance()
    {
        PlayerPrefs.SetInt(BalanceKey, Balance);
        PlayerPrefs.Save();
    }
}