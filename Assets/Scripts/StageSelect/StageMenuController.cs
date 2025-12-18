using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

//左側のステージ一覧を生成して管理するクラス
public class StageMenuController : MonoBehaviour
{
    [Header("UI設定")]
    [SerializeField] private Transform stageListParent;
    [SerializeField] private GameObject stageItemPrefab;
    [SerializeField] private StageDetailPanel detailPanel;

    [Header("ステージデータ")]
    [SerializeField] private List<StageData> stages;

    private BGMManager bgmManager;

    private void Start()
    {
        PopulateStageList();
        bgmManager = BGMManager.Instance;
        if (bgmManager != null)
        {
            bgmManager.PlayBGM("Oribnary-low");
        }
    }

    private void PopulateStageList()
    {
        foreach (var data in stages)
        {
            GameObject itemObj = Instantiate(stageItemPrefab, stageListParent);
            StageItem stageItem = itemObj.GetComponent<StageItem>();
            stageItem.Initialize(data, this);
        }
    }

    public void ShowDatailPanel(StageData data)
    {
        if(detailPanel != null)
        {
            detailPanel.gameObject.SetActive(true);
            detailPanel.ShowDetails(data);
        }
        else
        {
            Debug.LogWarning("詳細パネルがコンポネートされていません");
        }
        
    }
}