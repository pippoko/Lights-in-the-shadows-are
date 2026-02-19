using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Numerics;

//調査パート時の選択操作についてのコード
public class SelectionBoxController : MonoBehaviour
{
    [Header("UI")]
    public GameObject selectionBoxObject;
    public Canvas canvas;
    
    [Header("Drag 判定")]
    public float clickThreshold = 0.15f; //これ以下はクリックとして扱う
    public float dragThreshold = 10f;  // 移動量

    private UnityEngine.Vector2 startLocalPos;
    private UnityEngine.Vector2 startScreenPos;
    private float pressTime;
    private bool isDragging = false;

    void Start()
    {
        if(selectionBoxObject != null)
            selectionBoxObject.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        //ダイアログ中である時、選択操作に行かないようにする
        if(!GameManager.Instance.IsInputEnabled())
            return;

        //UI上にマウスがある場合、選択操作に行かないようにする  
        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        //マウスが押された時
        if(Input.GetMouseButtonDown(0))
        {
            pressTime = Time.time;
            startLocalPos = Input.mousePosition;
            isDragging = false;
        }

        //長押しして、ドラックしている時
        if(Input.GetMouseButton(0))
        {
            if(!isDragging)
            {
                float heldTime = Time.time - pressTime;
                float distance = UnityEngine.Vector2.Distance(startLocalPos, Input.mousePosition);

                // ドラッグ開始条件を満たしていた場合
                if(heldTime >= clickThreshold && distance >= dragThreshold)
                {
                    isDragging = true;

                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        canvas.transform as RectTransform,
                        startLocalPos,
                        canvas.worldCamera,
                        out startScreenPos
                    );

                    if(selectionBoxObject != null)
                        selectionBoxObject.SetActive(true);
                }
            }

            if(isDragging)
            {
                UnityEngine.Vector2 currentScreenPos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvas.transform as RectTransform,
                    Input.mousePosition,
                    canvas.worldCamera,
                    out currentScreenPos
                );

                UnityEngine.Vector2 size = currentScreenPos - startScreenPos;
                if(selectionBoxObject != null)
                {
                    var rt = selectionBoxObject.GetComponent<RectTransform>();
                    if(rt != null)
                    {
                        rt.anchoredPosition = startScreenPos + size / 2;
                        rt.sizeDelta = new UnityEngine.Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
                    }
                }
            }
        }

        //マウスを離した時
        if(Input.GetMouseButtonUp(0))
        {   
            // 短押しの場合は無視
            if(!isDragging)
            {    
                return;
            }
            isDragging = false;
            if(selectionBoxObject != null)
                selectionBoxObject.SetActive(false);

            // GameObject 自体を渡すように変更
            JudgeSelection(selectionBoxObject);
        }
    }
    Rect GetScreenRectFromSelectionBox()
    {
        if(selectionBoxObject == null) return new Rect();

        UnityEngine.Vector3[] corners = new UnityEngine.Vector3[4];
        var rt = selectionBoxObject.GetComponent<RectTransform>();
        if(rt == null) return new Rect();
        rt.GetWorldCorners(corners);

        UnityEngine.Vector3 min = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, corners[0]);
        UnityEngine.Vector3 max = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, corners[2]);
        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }

    void JudgeSelection(GameObject selectionObj)
    {
        // 既存の StrangeObject.IsCoveredBy が Rect を期待するため、
        // selectionObj からスクリーン Rect を取得して渡す
        Rect selectionRect = GetScreenRectFromSelectionBox();

        StrangeObject[] all = FindObjectsOfType<StrangeObject>();

        foreach(var obj in all)
        {
            if(obj.isFound) continue;

            if(selectionObj != null)
            {
                if(obj.IsCoveredBy(selectionRect))
                {
                    obj.OnSelectedCorrctly();
                    return;
                }
            }

            GameManager.Instance.OnWrongSelection();
        }
    }
}
