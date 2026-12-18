using UnityEngine;

public class RpsMinigame : MonoBehaviour
{
    public enum Choice
    {
        Rock = 0,
        Paper = 1,
        Scissors = 2
    }

    [SerializeField] private int defaultBet = 25;
    [SerializeField] private float baseWinMultiplier = 2f;
    [SerializeField] private Behaviour playerMovement;

    private bool isRoundActive;
    private int currentBet;

    public bool IsRoundActive => isRoundActive;
    public int CurrentBet => currentBet;
    public bool IsLevelComplete => RunProgress.IsComplete("rps");

    public void StartRound(int betAmount = -1)
    {
        int bet = GamblingRound.ScaledBet(betAmount > 0 ? betAmount : defaultBet);
        if (WalletManager.Instance == null || !WalletManager.Instance.TrySpend(bet))
        {
            Debug.Log("Not enough balance for bet.");
            return;
        }

        currentBet = bet;
        isRoundActive = true;
        SetPlayerMovementEnabled(false);
        Debug.Log($"RPS round started. Bet: ${currentBet}. Choose: 0 - Rock, 1 - Paper, 2 - Scissors.");
    }

    public void PlayTurn(Choice playerChoice)
    {
        if (!isRoundActive || WalletManager.Instance == null) return;

        Choice npcChoice = GetNpcChoice(playerChoice);
        int outcome = CompareChoices(playerChoice, npcChoice);

        if (outcome > 0)
        {
            int payout = GamblingRound.Payout(currentBet, baseWinMultiplier);
            WalletManager.Instance.AddFunds(payout);
            RunProgress.SetWins("rps", RunProgress.GetWins("rps") + 1);
            RunProgress.Complete("rps");
            Debug.Log($"Win! Player: {playerChoice}, NPC: {npcChoice}. Payout: +${payout}");
        }
        else if (outcome == 0)
        {
            WalletManager.Instance.AddFunds(currentBet);
            Debug.Log($"Draw! Both chose {playerChoice}. Bet ${currentBet} refunded.");
        }
        else
        {
            int refund = GamblingRound.Refund(currentBet);
            if (refund > 0) WalletManager.Instance.AddFunds(refund);
            Debug.Log($"Loss. Player: {playerChoice}, NPC: {npcChoice}. Insurance refund: ${refund}");
        }

        EndRound();
    }

    public void EndRound()
    {
        isRoundActive = false;
        currentBet = 0;
        WalletManager.Instance?.ConsumeRoundBuffs();
        SetPlayerMovementEnabled(true);
    }

    private Choice GetNpcChoice(Choice playerChoice)
    {
        float bonus = WalletManager.Instance != null ? WalletManager.Instance.WinChanceBonus : 0f;
        if (bonus > 0f && Random.value < bonus)
        {
            return GetLosingChoiceAgainst(playerChoice);
        }

        return (Choice)Random.Range(0, 3);
    }

    private static Choice GetLosingChoiceAgainst(Choice playerChoice) => playerChoice switch
    {
        Choice.Rock => Choice.Scissors,
        Choice.Paper => Choice.Rock,
        _ => Choice.Paper
    };

    private static int CompareChoices(Choice a, Choice b)
    {
        if (a == b) return 0;

        bool aWins = (a == Choice.Rock && b == Choice.Scissors)
                     || (a == Choice.Paper && b == Choice.Rock)
                     || (a == Choice.Scissors && b == Choice.Paper);
        return aWins ? 1 : -1;
    }

    private void SetPlayerMovementEnabled(bool enabled)
    {
        if (playerMovement != null) playerMovement.enabled = enabled;
    }
}
