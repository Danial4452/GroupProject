using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private GameSaveManager saveManager;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;

    private void OnEnable()
    {
        float vol = PlayerPrefs.GetFloat(GameSaveManager.VolumeKey, 1f);
        bool full = PlayerPrefs.GetInt(GameSaveManager.FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

        if (volumeSlider != null) volumeSlider.value = vol;
        if (fullscreenToggle != null) fullscreenToggle.isOn = full;
        GameSaveManager.ApplySettings(vol, full);
    }

    public void SaveAndClose()
    {
        float vol = volumeSlider != null ? volumeSlider.value : 1f;
        bool full = fullscreenToggle != null && fullscreenToggle.isOn;

        if (saveManager != null)
            saveManager.SaveSettings(vol, full);
        else
            GameSaveManager.ApplySettings(vol, full);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}