using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamblingUiController : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject rpsPanel;
    [SerializeField] private RpsMinigame rpsMinigame;
    [SerializeField] private BuffShop buffShop;

    [Header("RPS Buttons")]
    [SerializeField] private Button rockButton;
    [SerializeField] private Button paperButton;
    [SerializeField] private Button scissorsButton;
    [SerializeField] private Button closeButton;

    [Header("Shop Buttons")]
    [SerializeField] private Button winBuffButton;
    [SerializeField] private Button multBuffButton;

    private int lastShownBalance = int.MinValue;

    private void OnEnable()
    {
        if (rockButton != null) rockButton.onClick.AddListener(() => PlayChoice(RpsMinigame.Choice.Rock));
        if (paperButton != null) paperButton.onClick.AddListener(() => PlayChoice(RpsMinigame.Choice.Paper));
        if (scissorsButton != null) scissorsButton.onClick.AddListener(() => PlayChoice(RpsMinigame.Choice.Scissors));
        if (closeButton != null) closeButton.onClick.AddListener(CloseMinigame);

        if (buffShop != null)
        {
            if (winBuffButton != null) winBuffButton.onClick.AddListener(buffShop.BuyWinChanceBuff);
            if (multBuffButton != null) multBuffButton.onClick.AddListener(buffShop.BuyMultiplierBuff);
        }

        if (rpsPanel != null)
        {
            rpsPanel.SetActive(false);
        }
        GameplayLocks.Set(this, false);

        SyncBalance(force: true);
    }

    private void OnDisable()
    {
        if (rockButton != null) rockButton.onClick.RemoveAllListeners();
        if (paperButton != null) paperButton.onClick.RemoveAllListeners();
        if (scissorsButton != null) scissorsButton.onClick.RemoveAllListeners();
        if (closeButton != null) closeButton.onClick.RemoveAllListeners();
        if (winBuffButton != null) winBuffButton.onClick.RemoveAllListeners();
        if (multBuffButton != null) multBuffButton.onClick.RemoveAllListeners();
        GameplayLocks.Set(this, false);
    }

    private void LateUpdate()
    {
        SyncBalance(force: false);
    }

    public void OpenMinigame()
    {
        if (rpsPanel != null)
        {
            rpsPanel.SetActive(true);
        }
        GameplayLocks.Set(this, true);

        if (rpsMinigame != null && !rpsMinigame.IsRoundActive)
        {
            rpsMinigame.StartRound();
        }

        if (statusText != null)
        {
            statusText.text = rpsMinigame != null && rpsMinigame.IsRoundActive
                ? $"RPS: choose Rock, Paper or Scissors. Bet: ${rpsMinigame.CurrentBet}"
                : "Not enough balance to start the RPS round";
        }

        SyncBalance(force: true);
    }

    public void CloseMinigame()
    {
        if (rpsMinigame != null && rpsMinigame.IsRoundActive)
        {
            rpsMinigame.EndRound();
        }

        if (rpsPanel != null)
        {
            rpsPanel.SetActive(false);
        }
        GameplayLocks.Set(this, false);
    }

    private void PlayChoice(RpsMinigame.Choice choice)
    {
        if (rpsMinigame == null) return;

        if (!rpsMinigame.IsRoundActive)
        {
            rpsMinigame.StartRound();
            if (!rpsMinigame.IsRoundActive)
            {
                if (statusText != null) statusText.text = "Not enough balance to start the RPS round";
                return;
            }
        }

        int beforeBalance = WalletManager.Instance != null
            ? WalletManager.Instance.Balance + rpsMinigame.CurrentBet
            : 0;
        rpsMinigame.PlayTurn(choice);
        int afterBalance = WalletManager.Instance != null ? WalletManager.Instance.Balance : beforeBalance;

        if (statusText != null)
        {
            int delta = afterBalance - beforeBalance;
            string sign = delta >= 0 ? "+" : "";
            statusText.text = rpsMinigame.IsLevelComplete
                ? $"Level cleared! Balance change: {sign}${delta}"
                : $"You picked {choice} | Result: {sign}${delta}";
        }

        SyncBalance(force: true);
    }

    private void SyncBalance(bool force)
    {
        if (balanceText == null || WalletManager.Instance == null) return;

        int current = WalletManager.Instance.Balance;
        if (!force && current == lastShownBalance) return;

        lastShownBalance = current;
        balanceText.text = $"Balance: ${current}";
    }
}
