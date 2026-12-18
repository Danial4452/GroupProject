using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RouletteWheel : MonoBehaviour
{
    private readonly int[] numbers =
    {
        0, 32, 15, 19, 4, 21, 2, 25, 17,
        34, 6, 27, 13, 36, 11, 30, 8, 23,
        10, 5, 24, 16, 33, 1, 20, 14,
        31, 9, 22, 18, 29, 7, 28, 12,
        35, 3, 26
    };

    private readonly int[] redNumbers =
    {
        1, 3, 5, 7, 9, 12, 14, 16, 18,
        19, 21, 23, 25, 27, 30, 32, 34, 36
    };

    public int NumbersCount => numbers.Length;

    private Sprite wheelSprite;
    private Texture2D wheelTexture;
    private bool numbersSpawned;
    private Coroutine spinRoutine;

    private void Awake()
    {
        GenerateWheel();
        FixLayout();
    }

    public bool IsRed(int number) => System.Array.IndexOf(redNumbers, number) >= 0;

    public int GetNumber(int index) => numbers[Mathf.Clamp(index, 0, numbers.Length - 1)];

    public float GetTargetAngle(int index) => index * 360f / numbers.Length;

    public void SpinToIndex(int targetIndex, float duration, System.Action<int> onComplete)
    {
        if (spinRoutine != null)
            StopCoroutine(spinRoutine);

        spinRoutine = StartCoroutine(SpinRoutine(targetIndex, duration, onComplete));
    }

    private IEnumerator SpinRoutine(int targetIndex, float duration, System.Action<int> onComplete)
    {
        RectTransform rect = GetComponent<RectTransform>();
        float startZ = rect.localEulerAngles.z;
        float targetZ = 360f * 4f + GetTargetAngle(targetIndex);
        float endZ = Mathf.Repeat(startZ, 360f) + targetZ;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            float currentZ = Mathf.Lerp(startZ, endZ, eased);
            rect.localEulerAngles = new Vector3(0f, 0f, currentZ);
            yield return null;
        }

        rect.localEulerAngles = new Vector3(0f, 0f, GetTargetAngle(targetIndex));
        spinRoutine = null;
        onComplete?.Invoke(targetIndex);
    }

    private Transform FindChildIgnoreCase(string objectName)
    {
        if (transform.parent == null) return null;

        Transform direct = transform.parent.Find(objectName);
        if (direct != null) return direct;

        foreach (Transform child in transform.parent)
        {
            if (string.Equals(child.name, objectName, System.StringComparison.OrdinalIgnoreCase))
                return child;
        }

        return null;
    }

    private void SetLayout(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
    }

    private void SetElement(string objectName, float x, float y, float width, float height)
    {
        Transform obj = FindChildIgnoreCase(objectName);
        if (obj == null) return;

        RectTransform rect = obj.GetComponent<RectTransform>();
        if (rect != null)
            SetLayout(rect, x, y, width, height);
    }

    private void FixLayout()
    {
        SetLayout(GetComponent<RectTransform>(), 0, 75, 400, 400);

        SetElement("RouletteTitle", 0, 410, 700, 70);
        SetElement("WheelPointer", 0, 292, 60, 60);
        SetElement("ResultNumber", 0, 75, 120, 120);
        SetElement("StatusText", 0, -160, 700, 50);

        SetElement("RedButton", -170, -225, 280, 85);
        SetElement("BlackButton", 170, -225, 280, 85);

        SetElement("BetText", -170, -305, 280, 45);
        SetElement("WinsText", 170, -305, 280, 45);

        SetElement("CloseButton", 0, -390, 220, 60);

        Transform pointer = FindChildIgnoreCase("WheelPointer");
        Transform result = FindChildIgnoreCase("ResultNumber");

        if (pointer != null) pointer.SetAsLastSibling();
        if (result != null) result.SetAsLastSibling();

        if (result != null && result.TryGetComponent(out TMP_Text resultText))
        {
            resultText.alignment = TextAlignmentOptions.Center;
            resultText.fontSize = 65;
            resultText.raycastTarget = false;
        }

        if (pointer != null && pointer.TryGetComponent(out TMP_Text pointerText))
        {
            pointerText.alignment = TextAlignmentOptions.Center;
            pointerText.fontSize = 45;
            pointerText.raycastTarget = false;
        }
    }

    private void GenerateWheel()
    {
        int size = 1024;
        wheelTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color red = new Color32(184, 68, 81, 255);
        Color black = new Color32(17, 19, 29, 255);
        Color green = new Color32(53, 131, 102, 255);
        Color gold = new Color32(209, 183, 125, 255);
        Color centre = new Color32(34, 45, 75, 255);

        Color[] pixels = new Color[size * size];
        float radius = size / 2f;
        float step = 360f / numbers.Length;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - radius + 0.5f;
                float dy = y - radius + 0.5f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy) / radius;

                Color color;
                if (distance > 1f)
                {
                    color = Color.clear;
                }
                else if (distance > 0.97f || (distance > 0.30f && distance < 0.32f))
                {
                    color = gold;
                }
                else if (distance < 0.30f)
                {
                    color = centre;
                }
                else
                {
                    float angle = Mathf.Repeat(Mathf.Atan2(dx, dy) * Mathf.Rad2Deg + step / 2f, 360f);
                    int index = Mathf.Clamp(Mathf.FloorToInt(angle / step), 0, numbers.Length - 1);
                    int number = numbers[index];

                    color = number == 0 ? green : IsRed(number) ? red : black;
                    if (angle % step < 0.35f)
                        color = gold;
                }

                pixels[y * size + x] = color;
            }
        }

        wheelTexture.SetPixels(pixels);
        wheelTexture.Apply();

        wheelSprite = Sprite.Create(wheelTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));

        Image wheelImage = GetComponent<Image>();
        if (wheelImage == null)
            wheelImage = gameObject.AddComponent<Image>();

        wheelImage.sprite = wheelSprite;
        wheelImage.color = Color.white;
        wheelImage.raycastTarget = false;
        wheelImage.preserveAspect = true;
        wheelImage.type = Image.Type.Simple;

        if (numbersSpawned) return;
        numbersSpawned = true;

        for (int i = 0; i < numbers.Length; i++)
        {
            GameObject obj = new GameObject("Number_" + numbers[i], typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(transform, false);

            RectTransform rect = obj.GetComponent<RectTransform>();
            float angle = i * step * Mathf.Deg2Rad;
            SetLayout(rect, Mathf.Sin(angle) * 168f, Mathf.Cos(angle) * 168f, 30f, 25f);
            rect.localRotation = Quaternion.Euler(0, 0, -i * step);

            TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
            text.text = numbers[i].ToString();
            text.fontSize = 15;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
        }
    }

    private void OnDestroy()
    {
        if (wheelSprite != null) Destroy(wheelSprite);
        if (wheelTexture != null) Destroy(wheelTexture);
    }
}