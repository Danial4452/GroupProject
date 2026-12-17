using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DiceMinigame : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dicePanel;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button smallButton;
    [SerializeField] private Button bigButton;
    [SerializeField] private Button closeButton;

    [Header("Dice")]
    [SerializeField] private GameObject[] dots = new GameObject[7];
    [SerializeField] private RectTransform diceFace;

    [Header("Settings")]
    [SerializeField] private float rollDuration = 1.2f;
    [SerializeField] private int reward = 250;
    [SerializeField] private UnityEvent onWin;

    private bool isRolling;
    private bool hasWon;

    private readonly int[][] patterns =
    {
        new int[] { 3 },
        new int[] { 0, 6 },
        new int[] { 0, 3, 6 },
        new int[] { 0, 1, 5, 6 },
        new int[] { 0, 1, 3, 5, 6 },
        new int[] { 0, 1, 2, 4, 5, 6 }
    };

    private void Start()
    {
        smallButton.onClick.AddListener(ChooseSmall);
        bigButton.onClick.AddListener(ChooseBig);
        closeButton.onClick.AddListener(CloseMinigame);

        ShowDice(1);
        dicePanel.SetActive(false);
    }

    public void OpenMinigame()
    {
        dicePanel.SetActive(true);

        statusText.text = hasWon
            ? "LEVEL COMPLETED!"
            : "Choose BIG or SMALL";

        SetButtons(!hasWon);
    }

    public void CloseMinigame()
    {
        if (isRolling) return;

        dicePanel.SetActive(false);
    }

    public void ChooseSmall()
    {
        BeginRoll(false);
    }

    public void ChooseBig()
    {
        BeginRoll(true);
    }

    private void BeginRoll(bool chooseBig)
    {
        if (isRolling || hasWon) return;

        StartCoroutine(RollDice(chooseBig));
    }

    private IEnumerator RollDice(bool chooseBig)
    {
        isRolling = true;
        SetButtons(false);
        closeButton.interactable = false;

        statusText.text = "Rolling...";

        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            ShowDice(Random.Range(1, 7));

            diceFace.localRotation =
                Quaternion.Euler(0, 0, Random.Range(-15f, 15f));

            yield return new WaitForSecondsRealtime(0.08f);

            elapsed += 0.08f;
        }

        int result = Random.Range(1, 7);

        ShowDice(result);
        diceFace.localRotation = Quaternion.identity;

        bool resultIsBig = result >= 4;
        bool won = chooseBig == resultIsBig;

        if (won)
    {
        if (WalletManager.Instance != null)
        {
            WalletManager.Instance.AddFunds(reward);

            hasWon = true;

            statusText.text =
                $"Rolled {result} - YOU WIN! +${reward}";

            onWin?.Invoke();
        }
        else
        {
            statusText.text = "Wallet not found!";
            Debug.LogError("WalletManager is missing!");
        }
    }
        else
        {
            statusText.text =
                $"Rolled {result} - Try again!";
        }

        isRolling = false;
        closeButton.interactable = true;
        SetButtons(!hasWon);
    }

    private void ShowDice(int value)
    {
        foreach (GameObject dot in dots)
        {
            dot.SetActive(false);
        }

        foreach (int index in patterns[value - 1])
        {
            dots[index].SetActive(true);
        }
    }

    private void SetButtons(bool enabled)
    {
        smallButton.interactable = enabled;
        bigButton.interactable = enabled;
    }
}