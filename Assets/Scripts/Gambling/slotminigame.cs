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
    [SerializeField] private int pairReward = 100;
    [SerializeField] private int jackpotReward = 500;

    [SerializeField] private UnityEvent onWin;

    private bool isSpinning;
    private bool hasWon;

    public bool IsCompleted => hasWon;

    private void Start()
    {
        spinButton.onClick.AddListener(Spin);
        closeButton.onClick.AddListener(CloseMinigame);

        slotPanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        if (isSpinning) return;

        slotPanel.SetActive(true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : "TRY YOUR LUCK";
    }

    public void CloseMinigame()
    {
        if (isSpinning) return;

        slotPanel.SetActive(false);
    }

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

        if (!WalletManager.Instance.TrySpend(bet))
        {
            statusText.text = "NOT ENOUGH MONEY!";
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;

        spinButton.interactable = false;
        closeButton.interactable = false;

        statusText.text = "SPINNING...";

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

            yield return new WaitForSecondsRealtime(0.08f);
        }

        if (a == b && b == c)
        {
            WalletManager.Instance.AddFunds(jackpotReward);

            statusText.text =
                $"JACKPOT! +${jackpotReward - bet}";

            if (!hasWon)
            {
                hasWon = true;
                onWin?.Invoke();
            }
        }
        else if (a == b || a == c || b == c)
        {
            WalletManager.Instance.AddFunds(pairReward);

            statusText.text =
                $"PAIR! +${pairReward - bet}";
        }
        else
        {
            statusText.text = $"NO MATCH! -${bet}";
        }

        isSpinning = false;

        spinButton.interactable = true;
        closeButton.interactable = true;
    }

    public void RestoreProgress(bool completed)
    {
        hasWon = completed;
    }
}