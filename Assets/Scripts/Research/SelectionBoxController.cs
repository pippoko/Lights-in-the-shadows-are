using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//調査パート時の選択操作についてのコード
//※ GameUICanvas は Screen Space - Overlay 前提
//  (Overlay では UI の world position = スクリーンのピクセル座標になる)
public class SelectionBoxController : MonoBehaviour
{
    [Header("UI")]
    public GameObject selectionBoxObject;
    public Canvas canvas;
    [SerializeField] private Color boxColor = new Color(1f, 0f, 0f, 0.25f); //薄い赤

    [Header("Drag 判定")]
    public float clickThreshold = 0.15f; //(現在は未使用。将来クリック判定を足す時用)
    public float dragThreshold = 10f;    //この距離(px)以上動いたらドラッグ開始

    private RectTransform boxRect;
    private Vector2 startScreenPos;
    private bool isPressing = false; //有効な押下(UI外で押された)かどうか
    private bool isDragging = false;

    void Start()
    {
        if (canvas == null && selectionBoxObject != null)
            canvas = selectionBoxObject.GetComponentInParent<Canvas>();

        if (selectionBoxObject != null)
        {
            boxRect = selectionBoxObject.GetComponent<RectTransform>();

            //アンカーとピボットを中央に固定(position + sizeDelta で配置するため)
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.pivot = new Vector2(0.5f, 0.5f);

            Image img = selectionBoxObject.GetComponent<Image>();
            if (img != null)
            {
                img.color = boxColor;
                img.raycastTarget = false; //ボックス自体がクリックを遮らないように
            }

            selectionBoxObject.SetActive(false);
        }

        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            Debug.LogWarning("SelectionBoxController: Canvas が Screen Space - Overlay ではありません。位置計算がずれます。");
    }

    void Update()
    {
        //ダイアログ中などは操作を受け付けない。途中だった選択は破棄する
        if (GameManager.Instance != null && !GameManager.Instance.IsInputEnabled())
        {
            CancelSelection();
            return;
        }

        //押した瞬間だけ「UI上かどうか」を判定する
        //(ドラッグ中にUIの上を通っても選択を中断させない)
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                isPressing = false;
                return;
            }

            isPressing = true;
            isDragging = false;
            startScreenPos = Input.mousePosition;
        }

        if (!isPressing) return;

        //ドラッグ中
        if (Input.GetMouseButton(0))
        {
            Vector2 current = Input.mousePosition;

            if (!isDragging && Vector2.Distance(startScreenPos, current) >= dragThreshold)
            {
                isDragging = true;
                if (selectionBoxObject != null)
                    selectionBoxObject.SetActive(true);
            }

            if (isDragging)
                UpdateBox(current);
        }

        //離した時(UI上で離しても必ずここを通る)
        if (Input.GetMouseButtonUp(0))
        {
            bool wasDragging = isDragging;
            Rect selectionRect = GetSelectionRect(Input.mousePosition);

            CancelSelection();

            if (wasDragging)
                JudgeSelection(selectionRect);
        }
    }

    //ボックスの見た目を更新する
    void UpdateBox(Vector2 currentScreenPos)
    {
        if (boxRect == null) return;

        Rect r = GetSelectionRect(currentScreenPos);
        float scale = (canvas != null) ? canvas.scaleFactor : 1f;

        //Overlay では world position = スクリーンのピクセル座標
        boxRect.position = new Vector3(r.center.x, r.center.y, boxRect.position.z);
        boxRect.sizeDelta = new Vector2(r.width / scale, r.height / scale);
    }

    //開始位置と現在位置からスクリーン座標の Rect を作る
    Rect GetSelectionRect(Vector2 currentScreenPos)
    {
        Vector2 min = Vector2.Min(startScreenPos, currentScreenPos);
        Vector2 max = Vector2.Max(startScreenPos, currentScreenPos);
        return new Rect(min.x, min.y, max.x - min.x, max.y - min.y);
    }

    //選択状態を全てリセットしてボックスを隠す
    void CancelSelection()
    {
        isPressing = false;
        isDragging = false;
        if (selectionBoxObject != null && selectionBoxObject.activeSelf)
            selectionBoxObject.SetActive(false);
    }

    void JudgeSelection(Rect selectionRect)
    {
        StrangeObject[] all = FindObjectsOfType<StrangeObject>();

        bool hit = false;
        foreach (var obj in all)
        {
            if (obj.isFound) continue;

            if (obj.IsCoveredBy(selectionRect))
            {
                obj.OnSelectedCorrctly();
                hit = true;
                break; //1回の選択で処理するのは1つだけ(ダイアログが重ならないように)
            }
        }

        //どれにも当たらなかった時だけ「ミス」にする
        if (!hit && GameManager.Instance != null)
            GameManager.Instance.OnWrongSelection();
    }
}