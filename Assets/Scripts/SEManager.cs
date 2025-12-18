using UnityEngine;

public class SEManager : MonoBehaviour
{
    public static SEManager Instance { get; private set; }

    [SerializeField]
    AudioClip[] soundEffects; // SEのAudioClipをInspectorから設定

    private AudioSource audioSource;

    void Start()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlaySE(string seName)
    {
        switch (seName)
        {
            case "Enter":
                audioSource.PlayOneShot(soundEffects[0]);
                break;
            case "ChangeScene":
                audioSource.PlayOneShot(soundEffects[1]);
                break;
        }
    } 
}