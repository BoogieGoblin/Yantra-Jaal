using UnityEngine;
using UnityEngine.UI;

public class UIFloatExpand : MonoBehaviour
{
    [SerializeField] private float waitTime = 1f;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatAmount = 20f;
    [SerializeField] private Vector2 expandedSize = new Vector2(1920, 1080); // Editable in Inspector

    private RectTransform rectTransform;
    private Vector2 originalAnchorMin;
    private Vector2 originalAnchorMax;
    private Vector2 originalOffsetMin;
    private Vector2 originalOffsetMax;
    private Vector3 originalPosition;
    private Vector2 originalSizeDelta;

    private Image image;
    private Coroutine floatCoroutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        // Save original layout settings
        originalAnchorMin = rectTransform.anchorMin;
        originalAnchorMax = rectTransform.anchorMax;
        originalOffsetMin = rectTransform.offsetMin;
        originalOffsetMax = rectTransform.offsetMax;
        originalPosition = rectTransform.anchoredPosition;
        originalSizeDelta = rectTransform.sizeDelta;

        // Start invisible
        if (image != null)
        {
            Color color = image.color;
            color.a = 0f;
            image.color = color;
        }
    }

    void OnEnable()
    {
        // Reset layout
        rectTransform.anchorMin = originalAnchorMin;
        rectTransform.anchorMax = originalAnchorMax;
        rectTransform.offsetMin = originalOffsetMin;
        rectTransform.offsetMax = originalOffsetMax;
        rectTransform.anchoredPosition = originalPosition;
        rectTransform.sizeDelta = originalSizeDelta;

        if (image != null)
        {
            Color color = image.color;
            color.a = 0f;
            image.color = color;
        }

        floatCoroutine = StartCoroutine(FadeInExpandAndFloat());
    }

    void OnDisable()
    {
        if (floatCoroutine != null)
            StopCoroutine(floatCoroutine);

        rectTransform.anchorMin = originalAnchorMin;
        rectTransform.anchorMax = originalAnchorMax;
        rectTransform.offsetMin = originalOffsetMin;
        rectTransform.offsetMax = originalOffsetMax;
        rectTransform.anchoredPosition = originalPosition;
        rectTransform.sizeDelta = originalSizeDelta;

        if (image != null)
        {
            Color color = image.color;
            color.a = 0f;
            image.color = color;
        }
    }

    private System.Collections.IEnumerator FadeInExpandAndFloat()
    {
        // Fade in
        if (image != null)
        {
            float elapsed = 0f;
            Color color = image.color;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                color.a = Mathf.Clamp01(elapsed / fadeDuration);
                image.color = color;
                yield return null;
            }
            color.a = 1f;
            image.color = color;
        }

        yield return new WaitForSeconds(waitTime);

        // Expand to custom size (centered)
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = expandedSize;

        Vector3 basePosition = rectTransform.anchoredPosition;

        // Start floating motion
        while (true)
        {
            float xOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;
            rectTransform.anchoredPosition = basePosition + new Vector3(xOffset, 0f, 0f);
            yield return null;
        }
    }
}
