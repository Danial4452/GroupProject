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

    public bool IsRoundActive => isRoundActive;

    public void StartRound(int betAmount = -1)
    {
        int bet = betAmount > 0 ? betAmount : defaultBet;
        if (WalletManager.Instance == null || !WalletManager.Instance.TrySpend(bet))
        {
            Debug.Log("Не хватает баланса для ставки.");
            return;
        }

        isRoundActive = true;
        SetPlayerMovementEnabled(false);
        Debug.Log($"Раунд Цуефа начался. Ставка: ${bet}. Выберите: 0 — Камень, 1 — Бумага, 2 — Ножницы.");
    }

    public void PlayTurn(Choice playerChoice)
    {
        if (!isRoundActive || WalletManager.Instance == null)
        {
            return;
        }

        Choice npcChoice = GetNpcChoice(playerChoice);
        int outcome = CompareChoices(playerChoice, npcChoice);

        if (outcome > 0)
        {
            int payout = Mathf.RoundToInt(defaultBet * (baseWinMultiplier + WalletManager.Instance.PayoutMultiplierBonus));
            WalletManager.Instance.AddFunds(payout);
            Debug.Log($"Победа! Игрок: {playerChoice}, NPC: {npcChoice}. Выплата: +${payout}");
        }
        else if (outcome == 0)
        {
            WalletManager.Instance.AddFunds(defaultBet);
            Debug.Log($"Ничья! Оба выбрали {playerChoice}. Ставка ${defaultBet} возвращена.");
        }
        else
        {
            int refund = Mathf.RoundToInt(defaultBet * WalletManager.Instance.LossRefundRatio);
            if (refund > 0)
            {
                WalletManager.Instance.AddFunds(refund);
            }
            Debug.Log($"Поражение. Игрок: {playerChoice}, NPC: {npcChoice}. Возврат по страховке: ${refund}");
        }

        EndRound();
    }

    public void EndRound()
    {
        isRoundActive = false;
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

    private static Choice GetLosingChoiceAgainst(Choice playerChoice)
    {
        return playerChoice switch
        {
            Choice.Rock => Choice.Scissors,
            Choice.Paper => Choice.Rock,
            _ => Choice.Paper
        };
    }

    private static int CompareChoices(Choice a, Choice b)
    {
        if (a == b)
        {
            return 0;
        }

        bool aWins = (a == Choice.Rock && b == Choice.Scissors)
                     || (a == Choice.Paper && b == Choice.Rock)
                     || (a == Choice.Scissors && b == Choice.Paper);
        return aWins ? 1 : -1;
    }

    private void SetPlayerMovementEnabled(bool enabled)
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = enabled;
        }
    }
}