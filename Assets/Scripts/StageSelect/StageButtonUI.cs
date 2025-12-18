using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class StageButtonUI : MonoBehaviour, IPointerClickHandler
{
    //それぞれつけるのは、呼び出す詳細パネルのもの！
    [Header("UIコンポーネント")]
    [SerializeField] private Image previewImage;
    [SerializeField] private TextMeshProUGUI stageNameText;
    [SerializeField] private Image talkIcon;
    [SerializeField] private Image researchIson;
    [SerializeField] private Image writeIcon;
    [SerializeField] private Image backgroundImage;
    [Header("オーバーレイアイコン")]
    [SerializeField] private Image overlayIconTalk;
    [SerializeField] private Image overlayIconResearch;
    [SerializeField] private Image overlayIconWrite;
    [SerializeField] private Image clearedOverlay;

    private StageData stageData;
    private StageSelectManager stageSelectManager;

    public void Initialize(StageData data, StageSelectManager manager)
    {
        this.stageData = data;
        this.stageSelectManager = manager;

        if (stageNameText != null)
            stageNameText.text = data.stageName;

        if (previewImage != null)
        {
            bool isCleard = PlayerPrefs.GetInt(data.stageID + "_cleared", 0) == 1;
            previewImage.sprite = isCleard ? data.clearedPreviewImage : data.previewImage;
        }

        SetIconActive(talkIcon, data.hasDialogue);
        SetIconActive(researchIson, data.hasResearch);
        SetIconActive(writeIcon, data.hasWriting);

        if (clearedOverlay != null)
            clearedOverlay.gameObject.SetActive(PlayerPrefs.GetInt(data.stageID + "_cleared", 0) == 1);
    
        overlayIconTalk.gameObject.SetActive(!data.hasDialogue);
        overlayIconResearch.gameObject.SetActive(!data.hasResearch);
        overlayIconWrite.gameObject.SetActive(!data.hasWriting);

        backgroundImage.sprite = data.isCleared ? data.clearedPreviewImage : data.previewImage;
    }

    private void SetIconActive(Image icon, bool isActive)
    {
        if (icon != null)
            icon.color = new Color(1f, 1f, 1f, isActive ? 1f : 0.3f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (stageSelectManager != null && stageData != null)
        {
            stageSelectManager.ShowStageDetail(stageData);
        }
    }

    public void SetData(StageData data, StageSelectManager manager)
    {
        Initialize(data, manager);
    }
}