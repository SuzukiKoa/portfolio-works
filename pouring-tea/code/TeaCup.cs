using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeaCup : MonoBehaviour
{
    [SerializeField] private float fillAmount = 0f;
    [SerializeField] private float maxFill = 10f;
    [SerializeField] private Slider fillSlider;
    [SerializeField] private Image fillImage;

    [SerializeField] private Color normalFillColor = new Color(0.294f, 0.180f, 0.122f);
    [SerializeField] private Color fullFillColor = new Color(1f, 0.843f, 0f);

    [SerializeField] private float animationTime = 0.3f;

    private bool isFull = false;

    public bool IsFull() => isFull;

    void Start()
    {
        if (fillImage != null)
            fillImage.color = normalFillColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tea") && !isFull)
        {
            fillAmount += 1f;
            fillAmount = Mathf.Min(fillAmount, maxFill);

            if (fillSlider != null)
                fillSlider.value = fillAmount / maxFill;

            Destroy(other.gameObject);

            if (fillAmount >= maxFill)
            {
                isFull = true;
                StartCoroutine(FullAnimation());
            }
        }
    }

    IEnumerator FullAnimation()
    {
        if (fillImage != null)
            fillImage.color = fullFillColor;

        Vector3 originalScale = fillSlider.transform.localScale;
        float t = 0f;
        while (t < animationTime)
        {
            t += Time.deltaTime;
            float scale = 1f + 0.2f * Mathf.Sin(t / animationTime * Mathf.PI);
            fillSlider.transform.localScale = originalScale * scale;
            yield return null;
        }
        fillSlider.transform.localScale = originalScale;
    }
}