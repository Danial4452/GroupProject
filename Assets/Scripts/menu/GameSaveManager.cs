using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSaveManager : MonoBehaviour
{
    public const string LastSceneKey = "Save_Scene";
    public const string VolumeKey = "Settings_MasterVolume";
    public const string FullscreenKey = "Settings_Fullscreen";

    [SerializeField] private string firstLevelSceneName = "Level1";
    [SerializeField] private int defaultBalance = 100;

    public static bool HasSavedGame() => PlayerPrefs.HasKey(LastSceneKey);

    public void SaveCurrentProgress()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "mainmenu") return;

        PlayerPrefs.SetString(LastSceneKey, sceneName);
        if (WalletManager.Instance != null)
            PlayerPrefs.SetInt("Wallet_Balance", WalletManager.Instance.Balance);
        PlayerPrefs.Save();
    }

    public void StartNewGame()
    {
        PlayerPrefs.DeleteKey(LastSceneKey);
        PlayerPrefs.SetInt("Wallet_Balance", defaultBalance);
        PlayerPrefs.Save();
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void ContinueGame()
    {
        if (!HasSavedGame()) return;
        string sceneName = PlayerPrefs.GetString(LastSceneKey, firstLevelSceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void SaveSettings(float volume01, bool fullscreen)
    {
        PlayerPrefs.SetFloat(VolumeKey, volume01);
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        ApplySettings(volume01, fullscreen);
    }

    public static void ApplySettings(float volume01, bool fullscreen)
    {
        AudioListener.volume = Mathf.Clamp01(volume01);
        Screen.fullScreen = fullscreen;
    }
}