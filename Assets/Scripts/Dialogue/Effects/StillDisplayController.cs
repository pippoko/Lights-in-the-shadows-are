using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StillDisplayController : MonoBehaviour
{
    public Image stillImage;
    private Coroutine currentRoutine;

    public static StillDisplayController Instance { get; private set; }

    public void ShowStill(string imageName)
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        if (imageName == "stop")
        {
            currentRoutine = StartCoroutine(FadeOut());
            return;
        }

        Sprite sprite = Resources.Load<Sprite>("Stills/" + imageName);
        if (sprite != null)
        {
            stillImage.sprite = sprite;
            stillImage.gameObject.SetActive(true);
            currentRoutine = StartCoroutine(FadeIn());
        }
        else
        {
            Debug.LogWarning($"スチル画像が見つかりません: {imageName}");
        }
    }

    IEnumerator FadeIn()
    {
        float duration = 0.5f;
        float time = 0f;
        Color c = stillImage.color;
        c.a = 0;
        stillImage.color = c;

        while (time < duration)
        {
            time += Time.deltaTime;
            c.a = Mathf.Lerp(0, 1, time / duration);
            stillImage.color = c;
            yield return null;
        }
    }

    IEnumerator FadeOut()
    {
        float duration = 0.5f;
        float time = 0f;
        Color c = stillImage.color;
        c.a = 1;
        stillImage.color = c;

        while (time < duration)
        {
            time += Time.deltaTime;
            c.a = Mathf.Lerp(1, 0, time / duration);
            stillImage.color = c;
            yield return null;
        }

        c.a = 0;
        stillImage.color = c;
        stillImage.gameObject.SetActive(false);
    }

    public void HideStill()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }
        stillImage.gameObject.SetActive(false);
    }
}