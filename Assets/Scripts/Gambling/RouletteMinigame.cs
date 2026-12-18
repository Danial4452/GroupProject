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
    private int EffectiveBet => GamblingRound.ScaledBet(betAmount);

    private void OnEnable()
    {
        wins = RunProgress.GetWins("roulette");
        GameplayLocks.Set(this, panel != null && panel.activeSelf);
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
        GameplayLocks.Set(this, false);
    }

    public void Close()
    {
        if (isSpinning) return;
        if (panel != null) panel.SetActive(false);
        else gameObject.SetActive(false);
        GameplayLocks.Set(this, false);
    }

    private void PlaceBet(bool betRed)
    {
        if (isSpinning || wheel == null) return;

        var wallet = WalletManager.Instance;
        int effectiveBet = EffectiveBet;
        if (wallet == null || !wallet.TrySpend(effectiveBet))
        {
            if (statusText != null) statusText.text = "Not enough balance";
            return;
        }

        isSpinning = true;
        SetButtonsInteractable(false);
        if (statusText != null) statusText.text = "Spinning...";

        int targetIndex = Random.Range(0, wheel.NumbersCount);
        int targetNumber = wheel.GetNumber(targetIndex);
        bool targetWins = targetNumber != 0 && wheel.IsRed(targetNumber) == betRed;
        if (!targetWins && GamblingRound.LuckSucceeds())
            targetIndex = FindWinningIndex(betRed);

        wheel.SpinToIndex(targetIndex, 2.2f, index =>
        {
            int number = wheel.GetNumber(index);
            bool won = number != 0 && wheel.IsRed(number) == betRed;

            if (resultText != null) resultText.text = number.ToString();

            if (won)
            {
                wins++;
                RunProgress.SetWins("roulette", wins);
                bool firstClear = false;
                if (wins >= winsToComplete)
                {
                    firstClear = RunProgress.Complete("roulette");
                }
                float mult = 2f + (wallet != null ? wallet.PayoutMultiplierBonus : 0f);
                int payout = Mathf.RoundToInt(effectiveBet * mult);
                AddToWallet(wallet, payout);
                wallet?.ConsumeRoundBuffs();
                if (statusText != null)
                    statusText.text = wins >= winsToComplete
                        ? firstClear
                            ? $"LEVEL COMPLETED! Net +${payout - effectiveBet} +${RunProgress.LevelClearReward} reward"
                            : $"LEVEL COMPLETED! Net +${payout - effectiveBet}"
                        : $"Win! Net +${payout - effectiveBet}";
            }
            else
            {
                int refund = GamblingRound.Refund(effectiveBet);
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

    private int FindWinningIndex(bool betRed)
    {
        for (int i = 0; i < wheel.NumbersCount; i++)
        {
            int number = wheel.GetNumber(i);
            if (number != 0 && wheel.IsRed(number) == betRed)
                return i;
        }

        return Random.Range(0, wheel.NumbersCount);
    }

    private void SetButtonsInteractable(bool value)
    {
        if (redButton != null) redButton.interactable = value;
        if (blackButton != null) blackButton.interactable = value;
    }

    private void RefreshTexts()
    {
        if (betText != null) betText.text = $"BET: ${EffectiveBet}";
        if (winsText != null) winsText.text = $"WINS: {wins}/{winsToComplete}";
    }
}
