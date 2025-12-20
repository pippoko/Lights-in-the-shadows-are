using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem.LowLevel;

//オープニングアニメーションの管理
public class OpeningController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image blackPanel;
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private Image titleBlur;
    [SerializeField] private Image titleImage;
    [SerializeField] private GameObject titleLogo;
    [SerializeField] private GameObject titleUI;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float warningDuration = 3f;
    [SerializeField] private float blinkDelay = 0.5f;

    private float idleTimer;
    private float idleThreshold = 15f; // ランダム演出発動までの時間

    private string secretCode = "test play";
    private string inputBuffer = "";
    private float inputTimer = 0f;
    private float inputResetTime = 5f; // 入力リセットまでの時間

    private void Start()
    {
        blackPanel.gameObject.SetActive(false);
        warningPanel.SetActive(false);
        titleBlur.gameObject.SetActive(false);
        titleImage.gameObject.SetActive(false);
        titleLogo.SetActive(false);
        titleUI.SetActive(false);

        StartCoroutine(PlayOpeningSequence());
    }

    private void Update()
    {
        idleTimer += Time.deltaTime;

        if (idleTimer > idleThreshold)
        {
            PlayIdleAnimation();
            idleTimer = 0;
        }

        if (Input.anyKeyDown)
        {
            idleTimer = 0;

            foreach (char c in Input.inputString)
            {
                if (char.IsLetterOrDigit(c) || c == ' ')
                {
                    inputBuffer += c;
                    inputTimer = 0;

                    if (inputBuffer.ToLower().Contains("secretCode"))
                    {
                        SceneManager.LoadScene("ResearchScene"); // 任意のシーン名
                    }
                }
            }
        }

        if (inputTimer > inputResetTime)
        {
            inputBuffer = "";
            inputTimer = 0;
        }
    }

    IEnumerator PlayOpeningSequence()
    {
        blackPanel.gameObject.SetActive(true);
        BGMManager.Instance.StopBGM(0f);

        //注意事項の表示
        warningPanel.SetActive(true);
        yield return new WaitForSeconds(warningDuration);
        warningPanel.SetActive(false);

        // 瞬き演出
        yield return StartCoroutine(FadeImage(titleBlur, 0f, 1f, fadeDuration));
        yield return new WaitForSeconds(blinkDelay);
        yield return StartCoroutine(FadeImage(titleBlur, 1f, 0f, fadeDuration));
        yield return new WaitForSeconds(blinkDelay);
        yield return StartCoroutine(FadeImage(titleBlur, 0f, 1f, fadeDuration));
        yield return new WaitForSeconds(blinkDelay);
        yield return StartCoroutine(FadeImage(titleBlur, 1f, 0f, fadeDuration));

        //はっきりした画像を表示させる
        titleImage.canvasRenderer.SetAlpha(0f);
        titleImage.gameObject.SetActive(true);
        titleImage.CrossFadeAlpha(1f, fadeDuration, true);
        BGMManager.Instance.PlayBGM("OP", fadeDuration);

        //ロゴ→UIの順に表示させる
        titleLogo.SetActive(true);
        CanvasGroup logoGroup = titleLogo.GetComponent<CanvasGroup>();
        if (logoGroup != null)
        {
            logoGroup.alpha = 0f;
            StartCoroutine(FadeCanvasGroup(logoGroup, 1f, fadeDuration));
        }
        yield return new WaitForSeconds(1f);

        titleUI.SetActive(true);
        CanvasGroup uiGroup = titleUI.GetComponent<CanvasGroup>();
        if (uiGroup != null)
        {
            uiGroup.alpha = 0f;
            StartCoroutine(FadeCanvasGroup(uiGroup, 1f, fadeDuration));
        }
    }

    void CheckSecretCode(string input)
    {
        if (input.ToLower().Contains("text play"))
        {
            SceneManager.LoadScene("WritingScene"); // 任意のシーン名
        }
    }

    void PlayIdleAnimation()
    {
        Debug.Log("ランダム演出発動");
        // ここでタイトル画像やロゴに対するアニメーションやエフェクト再生
    }

    IEnumerator FadeImage(Image image, float from, float to, float duration)
    {
        float time = 0f;
        Color color = image.color;
        color.a = from;
        image.color = color;
        image.gameObject.SetActive(true);

        while (time < duration)
        {
            float t = time / duration;
            color.a = Mathf.Lerp(from, to, t);
            image.color = color;
            time += Time.deltaTime;
            yield return null;
        }

        color.a = to;
        image.color = color;

        if (to == 0f)
        {
            image.gameObject.SetActive(false);
        }
    }
    
    IEnumerator FadeCanvasGroup(CanvasGroup group, float targetAlpha, float duration)
    {
        float startAlpha = group.alpha;
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            time += Time.deltaTime;
            yield return null;
        }

        group.alpha = targetAlpha;
    }
}