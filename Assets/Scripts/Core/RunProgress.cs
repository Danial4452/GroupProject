using UnityEngine;

public static class RunProgress
{
    public const int LevelClearReward = 50;
    static readonly string[] Ids = { "rps", "dice", "slots", "cards", "roulette" };

    public static float BetScale => 1f + 0.25f * CompletedCount;

    public static int CompletedCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < Ids.Length; i++)
            {
                if (IsComplete(Ids[i])) count++;
            }

            return count;
        }
    }

    public static bool IsComplete(string id) => PlayerPrefs.GetInt(DoneKey(id), 0) == 1;

    public static bool Complete(string id)
    {
        if (string.IsNullOrEmpty(id) || !System.Array.Exists(Ids, knownId => knownId == id) ||
            PlayerPrefs.GetInt(RewardKey(id), 0) == 1 || WalletManager.Instance == null)
            return false;

        PlayerPrefs.SetInt(DoneKey(id), 1);
        PlayerPrefs.SetInt(RewardKey(id), 1);
        WalletManager.Instance.AddFunds(LevelClearReward);
        PlayerPrefs.Save();
        return true;
    }

    public static void GrantPendingClearRewards()
    {
        WalletManager wallet = WalletManager.Instance;
        if (wallet == null) return;

        bool grantedAny = false;
        for (int i = 0; i < Ids.Length; i++)
        {
            string id = Ids[i];
            if (!IsComplete(id) || PlayerPrefs.GetInt(RewardKey(id), 0) == 1) continue;

            PlayerPrefs.SetInt(RewardKey(id), 1);
            wallet.AddFunds(LevelClearReward);
            grantedAny = true;
        }

        if (grantedAny) PlayerPrefs.Save();
    }

    public static int GetWins(string id) => PlayerPrefs.GetInt(WinsKey(id), 0);

    public static void SetWins(string id, int wins)
    {
        PlayerPrefs.SetInt(WinsKey(id), Mathf.Max(0, wins));
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        for (int i = 0; i < Ids.Length; i++)
        {
            PlayerPrefs.DeleteKey(DoneKey(Ids[i]));
            PlayerPrefs.DeleteKey(WinsKey(Ids[i]));
            PlayerPrefs.DeleteKey(RewardKey(Ids[i]));
        }

        PlayerPrefs.DeleteKey("Run_Allowances");
    }

    static string DoneKey(string id) => "Run_Done_" + id;

    static string WinsKey(string id) => "Run_Wins_" + id;

    static string RewardKey(string id) => "Run_Rewarded_" + id;
}
