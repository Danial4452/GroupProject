using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValue;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Button saveBackButton;
    [SerializeField] private Button settingsButton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplySavedSettings()
    {
        GameSaveManager.ApplySettings(GameSaveManager.LoadVolume(), GameSaveManager.LoadFullscreen());
    }

    void Start()
    {
        float volume = GameSaveManager.LoadVolume();
        bool fullscreen = GameSaveManager.LoadFullscreen();

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(volume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }

        SetVolume(volume);

        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (saveBackButton != null) saveBackButton.onClick.AddListener(SaveAndBack);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void SetVolume(float value)
    {
        bool fullscreen = fullscreenToggle != null ? fullscreenToggle.isOn : GameSaveManager.LoadFullscreen();
        GameSaveManager.SaveSettingsStatic(value, fullscreen);

        if (volumeValue != null)
            volumeValue.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void SetFullscreen(bool value)
    {
        float volume = volumeSlider != null ? volumeSlider.value : GameSaveManager.LoadVolume();
        GameSaveManager.SaveSettingsStatic(volume, value);
    }

    public void SaveAndBack()
    {
        PlayerPrefs.Save();
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}