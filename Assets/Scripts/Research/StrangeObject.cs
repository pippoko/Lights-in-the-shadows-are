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

    private Collider cachesCollider;
    private Bounds cachedBounds;

    private void Awake()
    {
        cachesCollider = GetComponent<Collider>();
        if(cachesCollider != null)
        {
            cachedBounds = cachesCollider.bounds;
            return;
        }

        Renderer renderer = GetComponent<Renderer>();
        if(renderer != null)
        {
            cachedBounds = renderer.bounds;
            return;
        }

        Debug.LogWarning(
            $"[StrangeObject] '{gameObject.name}' に Collider / Renderer がありません。囲い判定ができません。"
        
        );
 
    }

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

    public Rect GetScreenRect()
    {
        Vector3 min = Camera.main.WorldToScreenPoint(cachedBounds.min);
        Vector3 max = Camera.main.WorldToScreenPoint(cachedBounds.max);

        return new Rect(
            min.x, 
            min.y, 
            max.x - min.x, 
            max.y - min.y
        );
    }

    // 指定された範囲(selectionRect)に対して、このオブジェクトがどれだけ覆われているかを判定する
    public bool IsCoveredBy(Rect selectionRect)
    {
        Rect objRect = GetScreenRect();
        Rect overlap = GetRectIntersection(selectionRect, objRect);

        float overlapArea = overlap.width * overlap.height;
        float objArea = objRect.width * objRect.height;

        if(objArea <= 0f) return false;

        float rate = overlapArea / objArea;
        return rate >= requiredCoverage;
    }

    private Rect GetRectIntersection(Rect a, Rect b)
    {
        float xMin = Mathf.Max(a.xMin, b.xMin);
        float yMin = Mathf.Max(a.yMin, b.yMin);
        float xMax = Mathf.Min(a.xMax, b.xMax);
        float yMax = Mathf.Min(a.yMax, b.yMax);

        if (xMax >= xMin && yMax >= yMin)
        {
            return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
        }
        else
        {
            return new Rect(0, 0, 0, 0); // No intersection
        }
    }
}
