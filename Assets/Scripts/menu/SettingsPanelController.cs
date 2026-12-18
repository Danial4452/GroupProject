using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private GameSaveManager saveManager;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;

    void OnEnable()
    {
        float volume = GameSaveManager.LoadVolume();
        bool fullscreen = GameSaveManager.LoadFullscreen();

        if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(volume);
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
        GameSaveManager.ApplySettings(volume, fullscreen);
    }

    public void SaveAndClose()
    {
        float volume = volumeSlider != null ? volumeSlider.value : GameSaveManager.LoadVolume();
        bool fullscreen = fullscreenToggle != null && fullscreenToggle.isOn;

        if (saveManager != null)
            saveManager.SaveSettings(volume, fullscreen);
        else
            GameSaveManager.SaveSettingsStatic(volume, fullscreen);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}