using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RouletteMinigame : MonoBehaviour
{
    [SerializeField] private RouletteWheel wheel;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button redButton;
    [SerializeField] private Button blackButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winsText;
    [SerializeField] private int betAmount = 25;
    [SerializeField] private int winsToComplete = 2;

    private int wins;
    private bool isSpinning;

    private void OnEnable()
    {
        if (redButton != null) redButton.onClick.AddListener(() => PlaceBet(true));
        if (blackButton != null) blackButton.onClick.AddListener(() => PlaceBet(false));
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        RefreshTexts();
    }

    private void OnDisable()
    {
        if (redButton != null) redButton.onClick.RemoveAllListeners();
        if (blackButton != null) blackButton.onClick.RemoveAllListeners();
        if (closeButton != null) closeButton.onClick.RemoveAllListeners();
    }

    public void Close()
    {
        if (panel != null) panel.SetActive(false);
        else gameObject.SetActive(false);
    }

    private void PlaceBet(bool betRed)
    {
        if (isSpinning || wheel == null) return;

        var wallet = WalletManager.Instance;
        int effectiveBet = wallet != null && wallet.Balance < betAmount ? wallet.Balance : betAmount;
        if (effectiveBet <= 0 || (wallet != null && !wallet.TrySpend(effectiveBet)))
        {
            if (statusText != null) statusText.text = "Not enough balance";
            return;
        }

        isSpinning = true;
        SetButtonsInteractable(false);
        if (statusText != null) statusText.text = "Spinning...";

        int targetIndex = Random.Range(0, wheel.NumbersCount);
        wheel.SpinToIndex(targetIndex, 2.2f, index =>
        {
            int number = wheel.GetNumber(index);
            bool won = number != 0 && wheel.IsRed(number) == betRed;

            if (resultText != null) resultText.text = number.ToString();

            if (won)
            {
                wins++;
                float mult = 2f + (wallet != null ? wallet.PayoutMultiplierBonus : 0f);
                int payout = Mathf.RoundToInt(effectiveBet * mult);
                AddToWallet(wallet, payout);
                wallet?.ConsumeRoundBuffs();
                if (statusText != null) statusText.text = $"Win! +${payout}";
            }
            else
            {
                float refundRatio = wallet != null ? wallet.LossRefundRatio : 0f;
                int refund = Mathf.RoundToInt(effectiveBet * refundRatio);
                if (refund > 0) AddToWallet(wallet, refund);
                wallet?.ConsumeRoundBuffs();
                if (statusText != null) statusText.text = refund > 0 ? $"Refunded ${refund}" : "Lost";
            }

            isSpinning = false;
            SetButtonsInteractable(true);
            RefreshTexts();
        });
    }

    private static void AddToWallet(WalletManager wallet, int amount)
    {
        if (wallet == null || amount <= 0) return;
        wallet.AddFunds(amount);
    }

    private void SetButtonsInteractable(bool value)
    {
        if (redButton != null) redButton.interactable = value;
        if (blackButton != null) blackButton.interactable = value;
    }

    private void RefreshTexts()
    {
        if (betText != null) betText.text = $"BET: ${betAmount}";
        if (winsText != null) winsText.text = $"WINS: {wins}/{winsToComplete}";
    }
}