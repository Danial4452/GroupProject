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

    private const string VolumeKey = "MasterVolume";
    private const string FullscreenKey = "Fullscreen";

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettings()
    {
        AudioListener.volume =
            PlayerPrefs.GetFloat(VolumeKey, 0.8f);

        Screen.fullScreen =
            PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
    }

    private void Start()
    {
        float volume =
            PlayerPrefs.GetFloat(VolumeKey, 0.8f);

        bool fullscreen =
            PlayerPrefs.GetInt(FullscreenKey, 1) == 1;

        volumeSlider.SetValueWithoutNotify(volume);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        SetVolume(volume);

        volumeSlider.onValueChanged.AddListener(SetVolume);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

        settingsButton.onClick.AddListener(OpenSettings);
        saveBackButton.onClick.AddListener(SaveAndBack);

        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;

        volumeValue.text =
            Mathf.RoundToInt(value * 100) + "%";

        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;

        PlayerPrefs.SetInt(
            FullscreenKey, value ? 1 : 0);
    }

    public void SaveAndBack()
    {
        PlayerPrefs.Save();
        settingsPanel.SetActive(false);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}