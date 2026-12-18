using UnityEngine;

public static class GamblingRound
{
    public static int ScaledBet(int baseBet)
    {
        return Mathf.Max(1, Mathf.RoundToInt(baseBet * RunProgress.BetScale));
    }

    public static float Luck
    {
        get { return WalletManager.Instance != null ? WalletManager.Instance.WinChanceBonus : 0f; }
    }

    public static float MultiplierBonus
    {
        get { return WalletManager.Instance != null ? WalletManager.Instance.PayoutMultiplierBonus : 0f; }
    }

    public static bool LuckSucceeds()
    {
        float luck = Luck;
        return luck > 0f && Random.value < luck;
    }

    public static int Payout(int stake, float winMultiplier)
    {
        return Mathf.Max(0, Mathf.RoundToInt(stake * (winMultiplier + MultiplierBonus)));
    }

    public static int FlatPayout(int reward)
    {
        return Mathf.Max(0, Mathf.RoundToInt(reward * (1f + MultiplierBonus)));
    }

    public static int Refund(int stake)
    {
        float ratio = WalletManager.Instance != null ? WalletManager.Instance.LossRefundRatio : 0f;
        return Mathf.Max(0, Mathf.RoundToInt(stake * ratio));
    }

    public static void ConsumeBuffs()
    {
        WalletManager.Instance?.ConsumeRoundBuffs();
    }
}
