using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class SlotMinigame : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject slotPanel;
    [SerializeField] private Image reel1Image;
    [SerializeField] private Image reel2Image;
    [SerializeField] private Image reel3Image;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button closeButton;

    [Header("Symbols")]
    [SerializeField] private Sprite[] slotSymbols;

    [Header("Settings")]
    [SerializeField] private int bet = 50;
    [SerializeField] private int pairReward = 60;
    [SerializeField] private int jackpotReward = 240;

    [SerializeField] private UnityEvent onWin;

    private bool isSpinning;
    private bool hasWon;
    private int EffectiveBet => GamblingRound.ScaledBet(bet);

    public bool IsCompleted => hasWon;

    private void Start()
    {
        spinButton.onClick.AddListener(Spin);
        closeButton.onClick.AddListener(CloseMinigame);

        hasWon = RunProgress.IsComplete("slots");
        slotPanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        if (isSpinning) return;

        slotPanel.SetActive(true);
        GameplayLocks.Set(this, true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : $"TRY YOUR LUCK - BET ${EffectiveBet}";
    }

    public void CloseMinigame()
    {
        if (isSpinning) return;

        slotPanel.SetActive(false);
        GameplayLocks.Set(this, false);
    }

    private void OnDisable() => GameplayLocks.Set(this, false);

    public void Spin()
    {
        if (isSpinning) return;

        if (slotSymbols == null ||
            slotSymbols.Length != 4 ||
            System.Array.Exists(slotSymbols, s => s == null) ||
            reel1Image == null ||
            reel2Image == null ||
            reel3Image == null)
        {
            statusText.text = "CHECK SYMBOL SETTINGS!";
            return;
        }

        if (WalletManager.Instance == null)
        {
            statusText.text = "Wallet not found!";
            return;
        }

        if (bet <= 0)
        {
            statusText.text = "INVALID BET SETTINGS!";
            return;
        }

        int roundBet = EffectiveBet;
        if (!WalletManager.Instance.TrySpend(roundBet))
        {
            statusText.text = "NOT ENOUGH MONEY!";
            return;
        }

        StartCoroutine(SpinRoutine(roundBet));
    }

    private IEnumerator SpinRoutine(int roundBet)
    {
        isSpinning = true;

        spinButton.interactable = false;
        closeButton.interactable = false;

        statusText.text = $"SPINNING... BET ${roundBet}";

        int a = 0;
        int b = 0;
        int c = 0;

        for (int i = 0; i < 30; i++)
        {
            if (i < 15)
                a = Random.Range(0, slotSymbols.Length);

            if (i < 22)
                b = Random.Range(0, slotSymbols.Length);

            c = Random.Range(0, slotSymbols.Length);

            reel1Image.sprite = slotSymbols[a];
            reel2Image.sprite = slotSymbols[b];
            reel3Image.sprite = slotSymbols[c];

            yield return new WaitForSeconds(0.08f);
        }

        bool hasMatch = a == b || a == c || b == c;
        if (!hasMatch && GamblingRound.LuckSucceeds())
        {
            c = b;
            reel3Image.sprite = slotSymbols[c];
        }

        if (a == b && b == c)
        {
            int payout = GamblingRound.Payout(roundBet, (float)jackpotReward / Mathf.Max(1, bet));
            WalletManager.Instance.AddFunds(payout);

            statusText.text =
                $"JACKPOT! +${payout - roundBet}";

            if (!hasWon)
            {
                hasWon = true;
                bool firstClear = RunProgress.Complete("slots");
                if (firstClear)
                    statusText.text += $" | LEVEL REWARD +${RunProgress.LevelClearReward}";
                onWin?.Invoke();
            }
        }
        else if (a == b || a == c || b == c)
        {
            int payout = GamblingRound.Payout(roundBet, (float)pairReward / Mathf.Max(1, bet));
            WalletManager.Instance.AddFunds(payout);

            statusText.text =
                $"PAIR! +${payout - roundBet}";
        }
        else
        {
            int refund = GamblingRound.Refund(roundBet);
            if (refund > 0) WalletManager.Instance.AddFunds(refund);
            statusText.text = refund > 0
                ? $"NO MATCH! -${roundBet - refund} (refunded ${refund})"
                : $"NO MATCH! -${roundBet}";
        }

        GamblingRound.ConsumeBuffs();

        isSpinning = false;

        spinButton.interactable = true;
        closeButton.interactable = true;
    }

    public void RestoreProgress(bool completed)
    {
        hasWon = completed;
    }
}
