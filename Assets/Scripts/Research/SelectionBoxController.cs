using UnityEngine;
using UnityEngine.UI;

//調査パート時の選択操作についてのコード
public class SelectionBoxController : MonoBehaviour
{
    public RectTransform selectionBox;
    public Canvas canvas;
    private Vector2 startPos;
    private bool isDragging = false;

    void Start()
    {
        selectionBox.gameObject.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        //ダイアログ中である時、選択操作に行かないようにする
        if(!GameManager.Instance.IsInputEnabled())
            return;

        //マウスが押された時
        if(Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            //マウスで取得するRectTransformとCanvasのtransformを一致させる
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                Input.mousePosition,
                canvas.worldCamera,
                out startPos
            );
            selectionBox.gameObject.SetActive(true);
        }

        //長押しして、ドラックしている時
        if(isDragging && Input.GetMouseButton(0))
        {
            Vector2 currentMousePos = Input.mousePosition;
            //マウスのRectTransformとCanvasのRectTransformを一致させる
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                Input.mousePosition,
                canvas.worldCamera,
                out currentMousePos
            );
            Vector2 size = currentMousePos - startPos;

            //中心とサイズの調節
            selectionBox.anchoredPosition = startPos + size /2;
            selectionBox.sizeDelta = new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
        }

        //マウスを離した時
        if(Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            selectionBox.gameObject.SetActive(false);

            //UI座標での範囲チェックへ
            Rect selectionRect = new Rect(
                selectionBox.anchoredPosition - selectionBox.sizeDelta / 2,
                selectionBox.sizeDelta
            );
            FindStrageObjectInRect(selectionRect);
        }
    }

    //正しい調査アイテムを発見できた時に起動
    void FindStrageObjectInRect(Rect rect)
    {
        StrangeObject[] all = FindObjectsOfType<StrangeObject>();
        foreach (var obj in all)
        {
            RectTransform rt = obj.GetComponent<RectTransform>();
            if(rt == null) continue;

            Rect objectRect = new Rect(
                rt.anchoredPosition - rt.sizeDelta / 2,
                rt.sizeDelta
            );

            if(rect.Overlaps(objectRect))
            {
                obj.OnSelectedCorrctly();
                return;
            }
        }

        //誤選択
        GameManager.Instance.OnWrongSelection();
    }
}
