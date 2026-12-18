using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DiceMinigame : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dicePanel;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button smallButton;
    [SerializeField] private Button bigButton;
    [SerializeField] private Button closeButton;

    [Header("Dice")]
    [SerializeField] private GameObject[] dots = new GameObject[7];
    [SerializeField] private RectTransform diceFace;

    [Header("Settings")]
    [SerializeField] private float rollDuration = 1.2f;
    [SerializeField] private int bet = 25;
    [SerializeField] private int reward = 50;
    [SerializeField] private UnityEvent onWin;

    private bool isRolling;
    private bool hasWon;
    private int EffectiveBet => GamblingRound.ScaledBet(bet);

    private readonly int[][] patterns =
    {
        new int[] { 3 },
        new int[] { 0, 6 },
        new int[] { 0, 3, 6 },
        new int[] { 0, 1, 5, 6 },
        new int[] { 0, 1, 3, 5, 6 },
        new int[] { 0, 1, 2, 4, 5, 6 }
    };

    private void Start()
    {
        smallButton.onClick.AddListener(ChooseSmall);
        bigButton.onClick.AddListener(ChooseBig);
        closeButton.onClick.AddListener(CloseMinigame);

        ShowDice(1);
        hasWon = RunProgress.IsComplete("dice");
        dicePanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        dicePanel.SetActive(true);
        GameplayLocks.Set(this, true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : $"Choose BIG or SMALL - BET ${EffectiveBet}";

        SetButtons(!hasWon);
    }

    public void CloseMinigame()
    {
        if (isRolling) return;

        dicePanel.SetActive(false);
        GameplayLocks.Set(this, false);
    }

    private void OnDisable() => GameplayLocks.Set(this, false);

    public void ChooseSmall()
    {
        BeginRoll(false);
    }

    public void ChooseBig()
    {
        BeginRoll(true);
    }

    private void BeginRoll(bool chooseBig)
    {
        if (isRolling || hasWon) return;

        WalletManager wallet = WalletManager.Instance;
        if (wallet == null)
        {
            statusText.text = "Wallet not found!";
            return;
        }

        int roundBet = EffectiveBet;
        if (!wallet.TrySpend(roundBet))
        {
            statusText.text = $"Not enough money for ${roundBet} bet";
            return;
        }

        StartCoroutine(RollDice(chooseBig, roundBet));
    }

    private IEnumerator RollDice(bool chooseBig, int roundBet)
    {
        isRolling = true;
        SetButtons(false);
        closeButton.interactable = false;

        statusText.text = $"Rolling - BET ${roundBet}";

        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            ShowDice(Random.Range(1, 7));

            diceFace.localRotation =
                Quaternion.Euler(0, 0, Random.Range(-15f, 15f));

            yield return new WaitForSeconds(0.08f);

            elapsed += 0.08f;
        }

        int result = Random.Range(1, 7);
        bool won = chooseBig ? result >= 4 : result <= 3;
        if (!won && GamblingRound.LuckSucceeds())
        {
            result = chooseBig ? Random.Range(4, 7) : Random.Range(1, 4);
            won = true;
        }

        ShowDice(result);
        diceFace.localRotation = Quaternion.identity;

        if (won)
    {
        if (WalletManager.Instance != null)
        {
            int payout = GamblingRound.Payout(roundBet, (float)reward / Mathf.Max(1, bet));
            WalletManager.Instance.AddFunds(payout);

            hasWon = true;
            bool firstClear = RunProgress.Complete("dice");

            statusText.text =
                firstClear
                    ? $"Rolled {result} - YOU WIN! Net +${payout - roundBet}, level reward +${RunProgress.LevelClearReward}"
                    : $"Rolled {result} - YOU WIN! Net +${payout - roundBet}";

            onWin?.Invoke();
        }
        else
        {
            statusText.text = "Wallet not found!";
            Debug.LogError("WalletManager is missing!");
        }
    }
        else
        {
            int refund = GamblingRound.Refund(roundBet);
            if (refund > 0) WalletManager.Instance?.AddFunds(refund);
            statusText.text = refund > 0
                ? $"Rolled {result} - Lost ${roundBet - refund} (refunded ${refund})"
                : $"Rolled {result} - Lost ${roundBet}. Try again.";
        }

        isRolling = false;
        GamblingRound.ConsumeBuffs();
        closeButton.interactable = true;
        SetButtons(!hasWon);
    }

    private void ShowDice(int value)
    {
        foreach (GameObject dot in dots)
        {
            dot.SetActive(false);
        }

        foreach (int index in patterns[value - 1])
        {
            dots[index].SetActive(true);
        }
    }

    private void SetButtons(bool enabled)
    {
        smallButton.interactable = enabled;
        bigButton.interactable = enabled;
    }
}
