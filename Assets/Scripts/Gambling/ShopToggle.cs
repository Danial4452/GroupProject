using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopToggle : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button toggleButton;
    [SerializeField] private bool startClosed = true;

    private void Awake()
    {
        if (shopPanel != null && startClosed)
        {
            shopPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleShop);
        }
        GameplayLocks.Set(this, shopPanel != null && shopPanel.activeSelf);
    }

    private void OnDisable()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveListener(ToggleShop);
        }
        GameplayLocks.Set(this, false);
    }

    private void Update()
    {
        if (GameplayInput.ShopPressed() && !GameplayLocks.IsBlockedExcept(this))
        {
            ToggleShop();
        }
    }

    public void ToggleShop()
    {
        if (shopPanel == null) return;
        bool open = !shopPanel.activeSelf;
        shopPanel.SetActive(open);
        GameplayLocks.Set(this, open);
    }

    public void CloseShop()
    {
        if (shopPanel == null) return;
        shopPanel.SetActive(false);
        GameplayLocks.Set(this, false);
    }
}
