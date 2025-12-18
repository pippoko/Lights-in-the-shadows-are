using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageItem : MonoBehaviour
{
    [SerializeField] private Image previewImage;
    [SerializeField] private Image dialogueIcon;
    [SerializeField] private Image researchIcon;
    [SerializeField] private Image writingIcon;
    [SerializeField] private GameObject clearedOverlay;
    [SerializeField] private Button selectButton;
    [SerializeField] private TMP_Text stageNameText;

    private StageData stageData;
    private StageMenuController menuController;

    public void Initialize(StageData data, StageMenuController controller)
    {
        stageData = data;
        menuController = controller;

        if(stageNameText != null)
            stageNameText.text = data.stageName;

        if(previewImage != null)
        {
            bool isCleared = PlayerPrefs.GetInt(data.stageID + "_cleared", 0) == 1;
            previewImage.sprite = isCleared ? data.clearedPreviewImage : data.previewImage;
            if(clearedOverlay != null)
                clearedOverlay.SetActive(isCleared);
        }

        SetIconActive(dialogueIcon, data.hasDialogue);
        SetIconActive(researchIcon, data.hasResearch);
        SetIconActive(writingIcon, data.hasWriting);
    }

    public void OnSelectButtonClicked()
    {
        if (menuController != null)
        {
            menuController.ShowDatailPanel(stageData);
        }
        else
        {
            Debug.LogWarning("StageMenuControllerが設定されていません");
        }
    }

    private void SetIconActive(Image icon, bool isActive)
    {
        if (icon != null)
        {
            icon.color = new Color(1f, 1f, 1f, isActive ? 1f : 0.5f);
        }
    }
}