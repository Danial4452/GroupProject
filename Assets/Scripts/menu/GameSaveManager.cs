using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSaveManager : MonoBehaviour
{
    public const string LastSceneKey = "Save_Scene";
    public const string VolumeKey = "Settings_MasterVolume";
    public const string FullscreenKey = "Settings_Fullscreen";
    public const string PosXKey = "Save_PosX";
    public const string PosYKey = "Save_PosY";
    public const string HasPosKey = "Save_HasPos";

    const string LegacyVolumeKey = "MasterVolume";
    const string LegacyFullscreenKey = "Fullscreen";
    const string BalanceKey = "Wallet_Balance";

    [SerializeField] private string firstLevelSceneName = "Level2";
    [SerializeField] private int defaultBalance = 100;

    public static bool HasSavedGame() => PlayerPrefs.HasKey(LastSceneKey);

    public static float LoadVolume()
    {
        if (PlayerPrefs.HasKey(VolumeKey))
            return Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        if (PlayerPrefs.HasKey(LegacyVolumeKey))
            return Mathf.Clamp01(PlayerPrefs.GetFloat(LegacyVolumeKey, 0.8f));
        return 0.8f;
    }

    public static bool LoadFullscreen()
    {
        if (PlayerPrefs.HasKey(FullscreenKey))
            return PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
        if (PlayerPrefs.HasKey(LegacyFullscreenKey))
            return PlayerPrefs.GetInt(LegacyFullscreenKey, 1) == 1;
        return true;
    }

    public static void SaveSession(Transform player)
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "mainmenu") return;

        PlayerPrefs.SetString(LastSceneKey, sceneName);
        if (player != null)
        {
            PlayerPrefs.SetFloat(PosXKey, player.position.x);
            PlayerPrefs.SetFloat(PosYKey, player.position.y);
            PlayerPrefs.SetInt(HasPosKey, 1);
        }

        if (WalletManager.Instance != null)
            PlayerPrefs.SetInt(BalanceKey, WalletManager.Instance.Balance);

        PlayerPrefs.Save();
    }

    public static bool TryGetSavedPosition(out Vector2 position)
    {
        position = default;
        if (PlayerPrefs.GetInt(HasPosKey, 0) != 1) return false;
        if (PlayerPrefs.GetString(LastSceneKey, "") != SceneManager.GetActiveScene().name) return false;

        position = new Vector2(PlayerPrefs.GetFloat(PosXKey), PlayerPrefs.GetFloat(PosYKey));
        return true;
    }

    public static void ApplySettings(float volume01, bool fullscreen)
    {
        AudioListener.volume = Mathf.Clamp01(volume01);
        Screen.fullScreen = fullscreen;
    }

    public void SaveCurrentProgress()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        SaveSession(player != null ? player.transform : null);
    }

    public void StartNewGame()
    {
        Time.timeScale = 1f;
        GameplayLocks.ClearAll();
        RunProgress.Reset();
        PlayerPrefs.DeleteKey("Hud_AllowancesLeft");
        PlayerPrefs.DeleteKey(LastSceneKey);
        PlayerPrefs.DeleteKey(PosXKey);
        PlayerPrefs.DeleteKey(PosYKey);
        PlayerPrefs.DeleteKey(HasPosKey);
        PlayerPrefs.SetInt(BalanceKey, defaultBalance);
        PlayerPrefs.Save();
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void ContinueGame()
    {
        if (!HasSavedGame()) return;

        Time.timeScale = 1f;
        GameplayLocks.ClearAll();
        string sceneName = PlayerPrefs.GetString(LastSceneKey, firstLevelSceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void SaveSettings(float volume01, bool fullscreen)
    {
        WriteSettings(volume01, fullscreen);
    }

    public static void SaveSettingsStatic(float volume01, bool fullscreen)
    {
        WriteSettings(volume01, fullscreen);
    }

    static void WriteSettings(float volume01, bool fullscreen)
    {
        float volume = Mathf.Clamp01(volume01);
        int fullscreenValue = fullscreen ? 1 : 0;
        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.SetInt(FullscreenKey, fullscreenValue);
        PlayerPrefs.SetFloat(LegacyVolumeKey, volume);
        PlayerPrefs.SetInt(LegacyFullscreenKey, fullscreenValue);
        PlayerPrefs.Save();
        ApplySettings(volume, fullscreen);
    }
}
