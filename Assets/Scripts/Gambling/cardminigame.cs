using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CardMinigame : MonoBehaviour
{
    // With one of 13 ranks refunded on a tie, this keeps the no-buff return near 95%.
    private const float TargetReturnPerCard = 11.35f;
    [Header("UI")]
    [SerializeField] private GameObject cardPanel;
    [SerializeField] private TMP_Text currentValue;
    [SerializeField] private TMP_Text nextValue;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winsText;

    [Header("Buttons")]
    [SerializeField] private Button lowerButton;
    [SerializeField] private Button higherButton;
    [SerializeField] private Button closeButton;

    [Header("Settings")]
    [SerializeField] private int bet = 50;
    [SerializeField] private int requiredWins = 3;
    [SerializeField] private UnityEvent onWin;

    private int currentCard;
    private int wins;
    private bool isPlaying;
    private bool hasWon;
    private int EffectiveBet => GamblingRound.ScaledBet(bet);

    private void Start()
    {
        lowerButton.onClick.AddListener(ChooseLower);
        higherButton.onClick.AddListener(ChooseHigher);
        closeButton.onClick.AddListener(CloseMinigame);

        wins = RunProgress.GetWins("cards");
        hasWon = RunProgress.IsComplete("cards");
        currentCard = Random.Range(1, 14);

        UpdateUI();
        cardPanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        if (cardPanel.activeSelf) return;

        cardPanel.SetActive(true);
        GameplayLocks.Set(this, true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : $"Choose higher or lower. Payout changes with odds. Bet ${EffectiveBet}";

        UpdateUI();
        SetButtons(!hasWon);
    }

    public void CloseMinigame()
    {
        if (isPlaying) return;

        cardPanel.SetActive(false);
        GameplayLocks.Set(this, false);
    }

    private void OnDisable() => GameplayLocks.Set(this, false);

    public void ChooseHigher()
    {
        BeginRound(true);
    }

    public void ChooseLower()
    {
        BeginRound(false);
    }

    private void BeginRound(bool higher)
    {
        if (isPlaying || hasWon) return;

        if (WalletManager.Instance == null)
        {
            statusText.text = "Wallet not found!";
            return;
        }

        int roundBet = EffectiveBet;
        int favorableCards = higher ? 13 - currentCard : currentCard - 1;
        if (favorableCards <= 0)
        {
            statusText.text = "Choose the other direction";
            return;
        }

        if (!WalletManager.Instance.TrySpend(roundBet))
        {
            statusText.text = "Not enough money!";
            return;
        }

        float winMultiplier = TargetReturnPerCard / favorableCards;
        StartCoroutine(RevealCard(higher, roundBet, winMultiplier));
    }

    private IEnumerator RevealCard(bool higher, int roundBet, float winMultiplier)
    {
        isPlaying = true;
        SetButtons(false);
        closeButton.interactable = false;

        statusText.text = $"Drawing card... WIN PAYOUT x{winMultiplier:0.00}";

        for (int i = 0; i < 10; i++)
        {
            nextValue.text =
                CardName(Random.Range(1, 14));

            yield return new WaitForSeconds(0.08f);
        }

        int nextCard = Random.Range(1, 14);
        bool tie = nextCard == currentCard;
        bool won = higher
            ? nextCard > currentCard
            : nextCard < currentCard;

        if (!tie && !won && GamblingRound.LuckSucceeds())
        {
            nextCard = higher ? currentCard + 1 : currentCard - 1;
            won = true;
        }

        nextValue.text = CardName(nextCard);

        if (tie)
        {
            WalletManager.Instance.AddFunds(roundBet);
            statusText.text = "DRAW - Bet refunded";
        }
        else if (won)
        {
            int payout = GamblingRound.Payout(roundBet, winMultiplier);
            WalletManager.Instance.AddFunds(payout);
            wins++;
            RunProgress.SetWins("cards", wins);

            statusText.text = $"YOU WIN! +${payout - roundBet}";

            if (wins >= requiredWins)
            {
                bool firstClear = RunProgress.Complete("cards");
                hasWon = RunProgress.IsComplete("cards");
                statusText.text = firstClear
                    ? $"LEVEL COMPLETED! +${payout - roundBet} +${RunProgress.LevelClearReward} reward"
                    : $"LEVEL COMPLETED! +${payout - roundBet}";
                onWin?.Invoke();
            }
        }
        else
        {
            int refund = GamblingRound.Refund(roundBet);
            if (refund > 0) WalletManager.Instance.AddFunds(refund);
            statusText.text = refund > 0
                ? $"YOU LOSE! -${roundBet - refund} (refunded ${refund})"
                : $"YOU LOSE! -${roundBet}";
        }

        GamblingRound.ConsumeBuffs();

        winsText.text =
            $"WINS: {wins}/{requiredWins}";

        yield return new WaitForSeconds(1.2f);

        currentCard = nextCard;
        UpdateUI();

        isPlaying = false;
        closeButton.interactable = true;
        SetButtons(!hasWon);
    }

    private string CardName(int value)
    {
        switch (value)
        {
            case 1: return "A";
            case 11: return "J";
            case 12: return "Q";
            case 13: return "K";
            default: return value.ToString();
        }
    }

    private void UpdateUI()
    {
        currentValue.text = CardName(currentCard);
        nextValue.text = "?";
        betText.text = $"BET: ${EffectiveBet}";
        winsText.text =
            $"WINS: {wins}/{requiredWins}";
    }

    private void SetButtons(bool enabled)
    {
        lowerButton.interactable = enabled && currentCard > 1;
        higherButton.interactable = enabled && currentCard < 13;
    }
}
