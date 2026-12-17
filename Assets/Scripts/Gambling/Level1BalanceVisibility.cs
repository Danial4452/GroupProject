using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1BalanceVisibility : MonoBehaviour
{
    [SerializeField] private GameObject bottomBalanceText;
    [SerializeField] private GameObject rpsPanel;
    [SerializeField] private string level1SceneName = "Level1";
    [SerializeField] private string level1TriggerName = "lv1trigger";

    private bool _insideLevel1Area;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
        RefreshVisibility();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void Update()
    {
        RefreshVisibility();
    }

    public void SetInsideLevel1Area(bool isInside)
    {
        _insideLevel1Area = isInside;
        RefreshVisibility();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshVisibility();
    }

    private void OnActiveSceneChanged(Scene previous, Scene current)
    {
        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        if (bottomBalanceText == null) return;

        bool panelOpen = rpsPanel != null && rpsPanel.activeInHierarchy;
        bool inLevel1Scene = !string.IsNullOrEmpty(level1SceneName) &&
                             SceneManager.GetActiveScene().name == level1SceneName;
        bool insideTrigger = _insideLevel1Area;

        if (!insideTrigger && !string.IsNullOrEmpty(level1TriggerName))
        {
            GameObject triggerObj = GameObject.Find(level1TriggerName);
            if (triggerObj != null && triggerObj.activeInHierarchy)
            {
                insideTrigger = true;
            }
        }

        bool shouldHide = panelOpen || inLevel1Scene || insideTrigger;
        bottomBalanceText.SetActive(!shouldHide);
    }
}