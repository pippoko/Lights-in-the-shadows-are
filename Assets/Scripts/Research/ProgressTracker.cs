using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;

public class ProgressTracker : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private GameObject progressItemPrefab;
    [SerializeField] private Transform contentParent;

    private Dictionary<string, GameObject> itemMap = new Dictionary<string, GameObject>();

    ///<summary>
    /// 撮影対象のobjectNameを追加(初回のみ)
    /// </summary>
    public void AddItem(string objectName)
    {
        if (itemMap.ContainsKey(objectName)) return;

        GameObject newItem = Instantiate(progressItemPrefab, contentParent);
        newItem.transform.localScale = Vector3.one;

        TextMeshProUGUI nameText = newItem.transform.Find("ObjectName")?.GetComponent<TextMeshProUGUI>();
        if (nameText != null)
            nameText.text = objectName;

        Image checkImage = newItem.transform.Find("CheckBox")?.GetComponent<Image>();
        if (checkImage != null)
            checkImage.enabled = false;

        itemMap[objectName] = newItem;
    }

    ///<summary>
    /// 該当の項目にチェックマークをつける
    /// </summary>
    public void MarkChecked(string objectName)
    {
        if (itemMap.TryGetValue(objectName, out GameObject item))
        {
            Image checkImage = item.GetComponentInChildren<Image>();
            if (checkImage != null)
                checkImage.enabled = true;
        }
        else
        {
            Debug.LogWarning($"[{objectName}] が進捗パネルに登録されていません！");
        }
    }
}