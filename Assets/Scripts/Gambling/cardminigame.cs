using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CardMinigame : MonoBehaviour
{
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

    private void Start()
    {
        lowerButton.onClick.AddListener(ChooseLower);
        higherButton.onClick.AddListener(ChooseHigher);
        closeButton.onClick.AddListener(CloseMinigame);

        currentCard = Random.Range(1, 14);

        UpdateUI();
        cardPanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        if (cardPanel.activeSelf) return;

        cardPanel.SetActive(true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : "Choose higher or lower";

        UpdateUI();
        SetButtons(!hasWon);
    }

    public void CloseMinigame()
    {
        if (isPlaying) return;

        cardPanel.SetActive(false);
    }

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

        if (!WalletManager.Instance.TrySpend(bet))
        {
            statusText.text = "Not enough money!";
            return;
        }

        StartCoroutine(RevealCard(higher));
    }

    private IEnumerator RevealCard(bool higher)
    {
        isPlaying = true;
        SetButtons(false);
        closeButton.interactable = false;

        statusText.text = "Drawing card...";

        for (int i = 0; i < 10; i++)
        {
            nextValue.text =
                CardName(Random.Range(1, 14));

            yield return new WaitForSecondsRealtime(0.08f);
        }

        int nextCard = Random.Range(1, 14);
        nextValue.text = CardName(nextCard);

        bool tie = nextCard == currentCard;

        bool won = higher
            ? nextCard > currentCard
            : nextCard < currentCard;

        if (tie)
        {
            WalletManager.Instance.AddFunds(bet);
            statusText.text = "DRAW - Bet refunded";
        }
        else if (won)
        {
            WalletManager.Instance.AddFunds(bet * 2);
            wins++;

            statusText.text = $"YOU WIN! +${bet}";

            if (wins >= requiredWins)
            {
                hasWon = true;
                statusText.text = "LEVEL COMPLETED!";
                onWin?.Invoke();
            }
        }
        else
        {
            statusText.text = $"YOU LOSE! -${bet}";
        }

        winsText.text =
            $"WINS: {wins}/{requiredWins}";

        yield return new WaitForSecondsRealtime(1.2f);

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
        betText.text = $"BET: ${bet}";
        winsText.text =
            $"WINS: {wins}/{requiredWins}";
    }

    private void SetButtons(bool enabled)
    {
        lowerButton.interactable = enabled;
        higherButton.interactable = enabled;
    }
}