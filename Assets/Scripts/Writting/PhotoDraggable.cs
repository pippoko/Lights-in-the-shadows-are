using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PhotoDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Sprite photoSprite;
    public GameObject overlayPrefab;
    public Vector2 imageSize = new Vector2(200, 160);

    private Transform originalParent;
    //ドラッグ中に表示される「つまんでいる時」画像
    private GameObject draggingIcon;
    private Canvas canvas;
    private GameObject overlayInstance;
    public string photoID;

    private bool isPlaced = false;
    public bool isAssigned = false;

    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.sizeDelta = imageSize;
        }       
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if(isPlaced) return; //既に配置済であれば操作不可

        draggingIcon = new GameObject("DraggingIcon");
        draggingIcon.transform.SetParent(canvas.transform, false);

        Image image = draggingIcon.AddComponent<Image>();
        image.sprite = photoSprite;
        image.raycastTarget = false;
        draggingIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(200,160);
        
        originalParent = transform.parent;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(isPlaced || draggingIcon == null) return;
        //ドラッグ中は画像を同じにして、表示サイズも揃える
        draggingIcon.GetComponent<Image>().sprite = photoSprite;
        var rectTransform = draggingIcon.GetComponent<RectTransform>();
        rectTransform.sizeDelta = GetComponent<RectTransform>().sizeDelta;

        draggingIcon.transform.position = eventData.position;
      
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(isPlaced) return;

        if(draggingIcon != null)
        {
            Destroy(draggingIcon);
        }

        GameObject dropTarget = eventData.pointerCurrentRaycast.gameObject;

        //もし空白のドロップエリアに写真が置かれたら
        if (dropTarget != null && dropTarget.TryGetComponent(out PhotoDropArea dropArea))
        {
            Debug.Log("Photo dropped into;" + dropTarget.name);

            dropArea.AssignPhoto(photoSprite, this);
            AddOverlay(transform);
            isPlaced = true;
        }
        else
        {
            Debug.Log("Drop failed : No valid drop target.");
        }
    }

    public GameObject AddOverlay(Transform parent)
    {
        GameObject overlay = new GameObject("Overlay");
        overlay.transform.SetParent(parent, false);

        Image img = overlay.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.5f);

        RectTransform rect = overlay.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return overlay;
    }

    //ポインター上で右クリックされたら画像や状況をリセットさせる
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isAssigned && eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("右クリックでリセット");

            isAssigned = false;

            if (overlayInstance != null)
                Destroy(overlayInstance);

            var dropArea = GetComponentInParent<PhotoDropArea>();
            if (dropArea != null)
            {
                dropArea.ClearPhoto();
            }
        }
    }

    public void SetDraggble(bool isActive)
    {
        GetComponent<Image>().raycastTarget = isActive;
    }

    public void RemoveOverlay()
    {
        if (overlayInstance != null)
        {
            Destroy(overlayInstance);
            overlayInstance = null;
            isPlaced = false;
        }
    }

    public bool IsPlaced()
    {
        return isPlaced;
    }
}