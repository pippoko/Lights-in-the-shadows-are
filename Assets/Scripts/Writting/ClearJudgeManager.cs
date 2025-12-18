using System.Collections.Generic;
using UnityEngine;
using TMPro;

//執筆パートのクリア判定
public class ClearJudgeManager : MonoBehaviour
{
    //完全解答のペアをまとめる
    [System.Serializable]
    public class DropAnswerPair
    {
        public PhotoDropArea dropArea;
        public string correctPhotoID;
    }

    [Header("完全一致")]
    [SerializeField] private List<DropAnswerPair> answerPairs = new List<DropAnswerPair>();

    [Header("写真IDのカテゴリ")]
    [SerializeField] private List<string> validPhotoIDs = new List<string>();
    [SerializeField] private List<string> invalidPhotoIDs = new List<string>();
    [SerializeField] private List<string> ngPhotoIDs = new List<string>();

    [Header("評価表示UI")]
    [SerializeField] private TMP_Text resultText;
    public GameObject ClearPanel;

    private void Start()
    {
        ClearPanel.SetActive(false);   
    }
    //評価
    public void Evaluate()
    {
        bool hasNG = false;
        int correctCount = 0;
        int validCount = 0;
        int invalidCount = 0;
        int emptyCount = 0;

        foreach (var pair in answerPairs)
        {
            string placedID = pair.dropArea.GetPlacedPhotoID();
            Debug.Log($"DropArea: {pair.dropArea.name}, PlacedID: {placedID}");

            //空白かどうかを調べる
            if (string.IsNullOrEmpty(placedID))
            {
                Debug.Log($"❓IDが登録されていません（該当写真： {placedID})");
                emptyCount++;
                continue;
            }

            if (placedID == pair.correctPhotoID)
            {
                correctCount++;
                Debug.Log($"☑️完全解答！（該当写真： {placedID}）");
            }
            else if (ngPhotoIDs.Contains(placedID))
            {
                hasNG = true;
                Debug.Log($"❌NG写真アリ!（該当写真： {placedID}）");
            }
            else if (validPhotoIDs.Contains(placedID))
            {
                validCount++;
                Debug.Log($"⭕️証拠として使える写真！（該当写真： {placedID}）");
            }
            else if (invalidPhotoIDs.Contains(placedID))
            {
                invalidCount++;
                Debug.Log($"🔺証拠として使えない写真！（該当写真： {placedID}）");
            }
        }

        ClearPanel.SetActive(true);

        string result = "結果： ";
        if (hasNG)
        {
            result += "失敗！使ってはいけない写真が含まれています。";
        }
        else if (correctCount == answerPairs.Count)
        {
            result += "パーフェクト！全て正解です。";
        }
        else
        {
            result += "合格 : 正解" + correctCount + " / " + answerPairs.Count;
            result += ", 妥当な写真: " + validCount;
            if (invalidCount > 0)
                result += ", 間違い: " + invalidCount;
        }

        if (resultText != null)
            resultText.text = result;

        Debug.Log(result);
    }
}
