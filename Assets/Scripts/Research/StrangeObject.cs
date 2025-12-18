using UnityEngine;
using System.Collections.Generic;

public class StrangeObject : MonoBehaviour
{
    public bool isFound = false;

    [Header("発見された時に呼び出されるcsvファイル")]
    public string csvFileName;
    public string hintText;
    public int hintPriority = 0;

    [Header("データ保存用の管理")]
    public string id;
    public string objectName;

    [Header("演出用の写真風イメージ")]
    public Sprite photoSprite;

    //このアイテムが見つかったら
    public void OnSelectedCorrctly()
    {
        isFound = true;
        GameManager.Instance.OnCorrectSelection(this);
    }

    public StrangeObjectData ToData()
    {
        return new StrangeObjectData(id, objectName, photoSprite);
    }
}
