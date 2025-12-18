using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlashEffect : MonoBehaviour
{
    public Image flashImage;
    public float flashTime = 0.3f;

    void Start()
    {
        flashImage.gameObject.SetActive(false);

    }
    public void PlayFlash()
    {
        flashImage.gameObject.SetActive(true);
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        flashImage.color = new Color(1, 1, 1, 0);
        float timer = 0f;

        while (timer < flashTime)
        {
            float alpha = Mathf.Sin(timer / flashTime * Mathf.PI);
            flashImage.color = new Color(1, 1, 1, alpha);
            timer += Time.deltaTime;
            yield return null;
        }

        flashImage.color = new Color(1, 1, 1, 0);
    }
}