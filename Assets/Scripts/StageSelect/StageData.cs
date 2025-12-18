using UnityEngine;
using UnityEngine.Android;

[CreateAssetMenu(fileName = "StageData", menuName = "Stage/StageData")]
public class StageData : ScriptableObject
{
    public string stageID;
    public string stageName;
    [TextArea] public string description;
    public Sprite previewImage;
    public Sprite clearedPreviewImage; //クリア後のプレビュー画像

    public bool hasDialogue;
    public bool hasResearch;
    public bool hasWriting;

    public string sceneName; //シーン名
    public bool isCleared; //クリア済みかどうか
}