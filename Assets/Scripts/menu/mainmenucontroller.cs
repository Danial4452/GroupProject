using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button quitButton;

    [Header("Game Scene")]
    [SerializeField] private string gameScene = "Level2";

    void Start()
    {
        Time.timeScale = 1f;
        GameplayLocks.SetPaused(false);

        if (newGameButton != null) newGameButton.onClick.AddListener(NewGame);
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(ContinueGame);
            continueButton.interactable = GameSaveManager.HasSavedGame();
        }

        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
    }

    public void NewGame()
    {
        GameSaveManager save = FindFirstObjectByType<GameSaveManager>();
        if (save != null)
        {
            save.StartNewGame();
            return;
        }

        SceneManager.LoadScene(gameScene);
    }

    public void ContinueGame()
    {
        if (!GameSaveManager.HasSavedGame()) return;

        GameSaveManager save = FindFirstObjectByType<GameSaveManager>();
        if (save != null)
        {
            save.ContinueGame();
            return;
        }

        SceneManager.LoadScene(PlayerPrefs.GetString(GameSaveManager.LastSceneKey, gameScene));
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
