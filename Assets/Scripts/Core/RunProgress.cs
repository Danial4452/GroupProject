using UnityEngine;

public static class RunProgress
{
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

    public static void MarkComplete(string id)
    {
        if (string.IsNullOrEmpty(id) || IsComplete(id)) return;

        PlayerPrefs.SetInt(DoneKey(id), 1);
        PlayerPrefs.Save();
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
        }

        PlayerPrefs.DeleteKey("Run_Allowances");
    }

    static string DoneKey(string id) => "Run_Done_" + id;

    static string WinsKey(string id) => "Run_Wins_" + id;
}
