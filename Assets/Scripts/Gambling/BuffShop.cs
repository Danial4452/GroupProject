using UnityEngine;
using UnityEngine.UI;

public class BuffShop : MonoBehaviour
{
    [Header("Costs")]
    [SerializeField] private int winBuffCost = 25;
    [SerializeField] private int multiplierBuffCost = 35;
    [SerializeField] private int insuranceBuffCost = 20;

    [Header("Buttons")]
    [SerializeField] private Button winBuffButton;
    [SerializeField] private Button multiplierButton;
    [SerializeField] private Button insuranceButton;

    [Header("Button Images (Alpha 0 -> 1)")]
    [SerializeField] private Image winBuffImage;
    [SerializeField] private Image multiplierImage;
    [SerializeField] private Image insuranceImage;

    private bool subscribed;

    private void Awake()
    {
        if (winBuffImage == null && winBuffButton != null) winBuffImage = winBuffButton.targetGraphic as Image;
        if (multiplierImage == null && multiplierButton != null) multiplierImage = multiplierButton.targetGraphic as Image;
        if (insuranceImage == null && insuranceButton != null) insuranceImage = insuranceButton.targetGraphic as Image;
    }

    private void OnEnable()
    {
        if (winBuffButton != null)
        {
            winBuffButton.onClick.RemoveListener(BuyWinBuff);
            winBuffButton.onClick.AddListener(BuyWinBuff);
        }
        if (multiplierButton != null)
        {
            multiplierButton.onClick.RemoveListener(BuyMultiplierBuff);
            multiplierButton.onClick.AddListener(BuyMultiplierBuff);
        }
        if (insuranceButton != null)
        {
            insuranceButton.onClick.RemoveListener(BuyInsuranceBuff);
            insuranceButton.onClick.AddListener(BuyInsuranceBuff);
        }

        TrySubscribeWallet();
        RefreshUI();
    }

    private void Start()
    {
        TrySubscribeWallet();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (winBuffButton != null) winBuffButton.onClick.RemoveListener(BuyWinBuff);
        if (multiplierButton != null) multiplierButton.onClick.RemoveListener(BuyMultiplierBuff);
        if (insuranceButton != null) insuranceButton.onClick.RemoveListener(BuyInsuranceBuff);

        UnsubscribeWallet();
    }

    private void TrySubscribeWallet()
    {
        if (subscribed) return;
        var w = WalletManager.Instance;
        if (w == null) return;

        w.OnBalanceChanged += OnWalletChanged;
        w.OnBuffsChanged += RefreshUI;
        subscribed = true;
    }

    private void UnsubscribeWallet()
    {
        if (!subscribed) return;
        var w = WalletManager.Instance;
        if (w != null)
        {
            w.OnBalanceChanged -= OnWalletChanged;
            w.OnBuffsChanged -= RefreshUI;
        }
        subscribed = false;
    }

    public void BuyWinChanceBuff() => BuyWinBuff();

    public void BuyWinBuff()
    {
        TrySubscribeWallet();
        var w = WalletManager.Instance;
        if (w == null || w.WinChanceBonus > 0f || !w.TrySpend(winBuffCost)) return;
        w.ApplyWinBuff(0.15f);
        RefreshUI();
    }

    public void BuyMultiplierBuff()
    {
        TrySubscribeWallet();
        var w = WalletManager.Instance;
        if (w == null || w.PayoutMultiplierBonus > 0f || !w.TrySpend(multiplierBuffCost)) return;
        w.ApplyMultiplierBuff(0.25f);
        RefreshUI();
    }

    public void BuyInsuranceBuff()
    {
        TrySubscribeWallet();
        var w = WalletManager.Instance;
        if (w == null || w.LossRefundRatio > 0f || !w.TrySpend(insuranceBuffCost)) return;
        w.ApplyInsuranceBuff(0.35f);
        RefreshUI();
    }

    private void OnWalletChanged(int _) => RefreshUI();

    private void RefreshUI()
    {
        var w = WalletManager.Instance;
        int balance = w != null ? w.Balance : 0;

        bool winBought = (w?.WinChanceBonus ?? 0f) > 0f;
        bool multBought = (w?.PayoutMultiplierBonus ?? 0f) > 0f;
        bool insBought = (w?.LossRefundRatio ?? 0f) > 0f;

        ApplyButtonAlpha(winBuffButton, winBuffImage, winBought, balance >= winBuffCost);
        ApplyButtonAlpha(multiplierButton, multiplierImage, multBought, balance >= multiplierBuffCost);
        ApplyButtonAlpha(insuranceButton, insuranceImage, insBought, balance >= insuranceBuffCost);
    }

    private static void ApplyButtonAlpha(Button button, Image image, bool isBought, bool canAfford)
    {
        if (button != null)
            button.interactable = !isBought && canAfford;

        if (image == null) return;

        Color c = image.color;
        c.a = isBought ? 1f : 0f;
        image.color = c;
    }
}
