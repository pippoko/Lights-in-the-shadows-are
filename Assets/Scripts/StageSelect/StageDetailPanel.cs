using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageDetailPanel : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] private Image previewImage;
    [SerializeField] private TextMeshProUGUI stageNameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button startButton;

    private StageData currentStage;

    public void Start()
    {
        gameObject.SetActive(false);
    }

    public void ShowDetails(StageData data)
    {
        currentStage = data;

        stageNameText.text = data.stageName;
        descriptionText.text = data.description;
        previewImage.sprite = data.previewImage;

        startButton.onClick.RemoveAllListeners();
        startButton.onClick.AddListener(() => LoadStage());
    }

    private void LoadStage()
    {
        if (!string.IsNullOrEmpty(currentStage.sceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(currentStage.sceneName);
        }
        else
        {
            Debug.LogWarning("ステージのシーン名が設定されていません: " + currentStage.stageName);
        }
    }
}