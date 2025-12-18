using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PhotoDisplayController : MonoBehaviour
{
    public Image photoImage;
    public float transitionTime = 0.5f;
    public Vector3 offScreenPosition; //表示前後のオフ位置
    public Vector3 onScreenPosition; //表示時の位置

    private Coroutine currentRoutine;

    void Awake()
    {
        photoImage.color = new Color(1, 1, 1, 0);
        photoImage.rectTransform.anchoredPosition = offScreenPosition;
        photoImage.gameObject.SetActive(false);
    }

    public void ShowPhoto(Sprite sprite)
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        photoImage.sprite = sprite;
        photoImage.gameObject.SetActive(true);
        currentRoutine = StartCoroutine(FadeMove(photoImage, 0f, 1f, offScreenPosition, onScreenPosition));
    }

    public void HidePhoto()
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(FadeMove(photoImage, 1f, 0f, onScreenPosition, offScreenPosition, () =>
        {
            photoImage.gameObject.SetActive(false);
        }));
    }

    private IEnumerator FadeMove(Image img, float fromAlpha, float toAlpha, Vector3 fromPos, Vector3 toPos, System.Action onComplete = null)
    {
        float timer = 0f;

        while (timer < transitionTime)
        {
            float t = timer / transitionTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, t);
            Vector3 pos = Vector3.Lerp(fromPos, toPos, t);
            img.color = new Color(1, 1, 1, alpha);
            img.rectTransform.anchoredPosition = pos;

            timer += Time.deltaTime;
            yield return null;
        }

        img.color = new Color(1, 1, 1, toAlpha);
        img.rectTransform.anchoredPosition = toPos;

        onComplete?.Invoke();
    }
}