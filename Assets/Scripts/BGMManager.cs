using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [System.Serializable]
    public class BGMData
    {
        //呼び出す時の名前
        public string bgmName;
        //原曲名
        public string originalName;
        //作曲者名
        public string creatorName;
        public AudioClip clip;

        // AudioClipを引数に取るコンストラクタを追加
        public BGMData(AudioClip clip)
        {
            this.clip = clip;
            this.bgmName = clip != null ? clip.name : "";
            this.originalName = "";
            this.creatorName = "";
        }
    }

    [Header("BGMリスト")]
    public List<BGMData> bgmList = new List<BGMData>();

    private AudioSource audioSource;
    private Dictionary<string, AudioClip> bgmDict;

    [Header("共通設定")]
    [Range(0f, 1f)] public float masterVolume = 1f;

    private Coroutine currentFadeCoroutine = null;
    private string nowPlayingName = "";

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        //Dictionaryへ変換
        bgmDict = new Dictionary<string, AudioClip>();
        foreach (var bgm in bgmList)
        {
            if (!bgmDict.ContainsKey(bgm.bgmName))
                bgmDict.Add(bgm.bgmName, bgm.clip);
        }
    }

    //BGMを流す
    public void PlayBGM(string name, float fadeTime = 1f)
    {
        if (!bgmDict.ContainsKey(name))
        {
            Debug.LogWarning("指定されたBGMが見つかりません: " + name);
        }

        if (audioSource.clip == bgmDict[name]) return;

        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(CrossFadeBGM(bgmDict[name], fadeTime));
    }

    //クロスフェードでBGMを差し替える
    private IEnumerator CrossFadeBGM(BGMData newBGM, float duration)
    {
        float startVolume = audioSource.volume;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0, t / duration);
            yield return null;
        }
        audioSource.Stop();

        //BGMを差し替える
        audioSource.clip = newBGM.clip;
        audioSource.Play();
        nowPlayingName = newBGM.bgmName;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(0, masterVolume, t / duration);
            yield return null;
        }

        audioSource.volume = masterVolume;
        currentFadeCoroutine = null;
    }

    private IEnumerator CrossFadeBGM(AudioClip newClip, float fadeTime)
    {
        yield return CrossFadeBGM(new BGMData(newClip), fadeTime);
    }

    //BGMを止める
    public void StopBGM(float fadeTime = 1f)
    {
        if (currentFadeCoroutine != null)
            StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(FadeOutCoroutine(fadeTime));
    }
    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startVolume = audioSource.volume;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0, t / duration);
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = masterVolume;
        nowPlayingName = "";
        currentFadeCoroutine = null;
    }

    public void PauseBGM() => audioSource.Pause();
    public void ResumeBGM() => audioSource.UnPause();

    public bool IsPlaying() => audioSource.isPlaying;

    public string GetNowPlayingName() => nowPlayingName;

    public void SetVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        audioSource.volume = masterVolume;
    }
}
