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

    [Header("判定用(囲い率)")]
    [Range(0.1f, 1f)]
    public float requiredCoverage = 0.5f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError($"{gameObject.name}にSpriteRendererがありません。");
        }
 
    }

    /// <summary>
    /// SelectionBoc にどれだけ覆われているかを判定する
    /// </summary>
    public bool IsCoveredBy(Rect selectionScreenRect)
    {
        if(spriteRenderer == null) return false;

        Bounds bounds = spriteRenderer.bounds;

        Rect objectScreenRect = ConvertBoundsToScreenRect(bounds);

        // 重なりrect
        Rect overlap = GetOverlapRect(selectionScreenRect, objectScreenRect);
        if (overlap.width <= 0 || overlap.height <= 0)
            return false;

        float overlapArea = overlap.width * overlap.height;
        float objectArea = objectScreenRect.width * objectScreenRect.height;

        float coverage = overlapArea / objectArea;

        return coverage >= requiredCoverage;
    }

    Rect ConvertBoundsToScreenRect(Bounds bounds)
    {
        Vector3 min = Camera.main.WorldToScreenPoint(bounds.min);
        Vector3 max = Camera.main.WorldToScreenPoint(bounds.max);

        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }

    Rect GetOverlapRect(Rect rectA, Rect rectB)
    {
        float xMin = Mathf.Max(rectA.xMin, rectB.xMin);
        float xMax = Mathf.Min(rectA.xMax, rectB.xMax);
        float yMin = Mathf.Max(rectA.yMin, rectB.yMin);
        float yMax = Mathf.Min(rectA.yMax, rectB.yMax);

        return new Rect(xMin, yMin, Mathf.Max(0, xMax - xMin), Mathf.Max(0, yMax - yMin));
    }

    // 正しく選択された時
    public void OnSelectedCorrctly()
    {
        isFound = true;
        GameManager.Instance.OnCorrectSelection(this);
        Debug.Log($"{objectName}が発見されました！");
        // ここでcsvファイルの読み込みやヒントの表示などを行う


    }

    public StrangeObjectData ToData()
    {
        return new StrangeObjectData(id, objectName, photoSprite);
    }
}
