using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class StrangeObjectData
{
    public string objectID; //オブジェクトの一時的な識別子
    public string displayName; //表示名
    public Sprite photo; //写真画像

    //メモに影響を与えるフラグ
    public List<string> associatedFlags = new();

    //コンストラクタ
    public StrangeObjectData(string id, string name, Sprite image = null)
    {
        objectID = id;
        displayName = name;
        photo = image;
    }
}