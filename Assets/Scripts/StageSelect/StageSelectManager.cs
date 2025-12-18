using System.Collections.Generic;
using UnityEngine; 
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Data.Common;

public class StageSelectManager : MonoBehaviour
{
    [Header("UIのプレファブとコンテンツ")]
    [SerializeField] private GameObject stageItemPrefab;
    [SerializeField] private Transform contentParent;

    [Header("パネルの情報")]
    [SerializeField] private TextMeshProUGUI stageTitle;
    [SerializeField] private TextMeshProUGUI stageDescription;
    [SerializeField] private Image stagePreview;
    [SerializeField] private Button startButton;

    [Header("ステージデータ")]
    [SerializeField] private List<StageData> stageDataList;

    private StageData selectedStage;

    void Start()
    {
        PopulateStageList();
        ClearDetailPanel();
    }

    void PopulateStageList()
    {
        foreach (var stageData in stageDataList)
        {
            GameObject buttonObj = Instantiate(stageItemPrefab, contentParent);
            StageButtonUI buttonUI = buttonObj.GetComponent<StageButtonUI>();
            buttonUI.SetData(stageData, this);
        }
    }

    public void ShowStageDetail(StageData data)
    {
        selectedStage = data;

        stageTitle.text = data.stageName;
        stageDescription.text = data.description;
        stagePreview.sprite = data.previewImage;
        startButton.interactable = true;
    }

    public void StartSelectedStage()
    {
        if (selectedStage != null)
        {
            SceneManager.LoadScene(selectedStage.sceneName);
        }
    }

    void ClearDetailPanel()
    {
        stageTitle.text = "";
        stageDescription.text = "";
        stagePreview.sprite = null;
        startButton.interactable = false;
    }
}