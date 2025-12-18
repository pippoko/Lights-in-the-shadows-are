using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StillController : MonoBehaviour
{
    public Image stillImage;
    public float fadeDuration = 0.5f;

    private Coroutine currentFade;

    public void ShowStill(string spriteName)
    {
        Sprite newSprite = Resources.Load<Sprite>("StillImages/" + spriteName);
        if (newSprite == null)
        {
            Debug.LogWarning($"指定されたスチル画像 '{spriteName}' が見つかりません。");
            return;
        }

        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }

        currentFade = StartCoroutine(FadeToNewStill(newSprite));
    }

    public void HideStill()
    {
        if (currentFade != null)
        {
            StopCoroutine(currentFade);
        }

        currentFade = StartCoroutine(FadeOutStill());
    }

    IEnumerator FadeToNewStill(Sprite newSprite)
    {
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            SetAlpha(1f - t / fadeDuration);
            yield return null;
        }

        stillImage.sprite = newSprite;

        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            SetAlpha(t / fadeDuration);
            yield return null;
        }

        SetAlpha(1f);
    }

    IEnumerator FadeOutStill()
    {
        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            SetAlpha(1f - t / fadeDuration);
            yield return null;
        }

        stillImage.sprite = null;
        SetAlpha(0f);
    }

    void SetAlpha(float alpha)
    {
        var color = stillImage.color;
        color.a = alpha;
        stillImage.color = color;
    }
}