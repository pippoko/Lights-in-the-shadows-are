using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//写真をドロップするエリアのスクリプト
public class PhotoDropArea : MonoBehaviour, IDropHandler, IPointerClickHandler
{

    private PhotoDraggable currentPhoto;
    private Image dropAreaImage;
    private GameObject overlay;

    void Awake()
    {
        dropAreaImage = GetComponent<Image>();
    }

    void Start()
    {
        if (dropAreaImage == null)
        {
            dropAreaImage = gameObject.AddComponent<Image>();
            dropAreaImage.color = Color.black;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        //ドロップされたオブジェクトを取得する
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        PhotoDraggable newPhoto = droppedObject.GetComponent<PhotoDraggable>();
        if (newPhoto == null) return;

        //既に写真がドロップされている場合は元に戻す
        if (currentPhoto != null)
        {
            currentPhoto.isAssigned = false;
            currentPhoto.SetDraggble(true);
        }

        Debug.Log($"写真がドロップされました。オブジェクト名：{gameObject.name}");

        //表示を更新
        Image dropAreaImage = GetComponent<Image>();
        dropAreaImage.sprite = newPhoto.photoSprite;
        dropAreaImage.color = Color.white;

        //オーバーレイを追加
        if (overlay != null) Destroy(overlay);
        overlay = newPhoto.AddOverlay(transform);

        newPhoto.isAssigned = true;

        newPhoto.SetDraggble(false);

        //現在の写真として記録
        currentPhoto = newPhoto;
    }

    //右クリックでリセット
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            ClearPhoto();
        }
    }

    public void AssignPhoto(Sprite photoSprite, PhotoDraggable photo)
    {
        if (currentPhoto != null)
        {
            currentPhoto.RemoveOverlay();
        }

        currentPhoto = photo;

        if (dropAreaImage != null)
        {
            dropAreaImage.sprite = photoSprite;
            dropAreaImage.color = Color.white;
        }

        currentPhoto.AddOverlay(transform);
    }

    public void ClearPhoto()
    {
        if (currentPhoto != null)
        {
            currentPhoto.SetDraggble(true);
            currentPhoto = null;
        }

        dropAreaImage.sprite = null;
        dropAreaImage.color = Color.black;

        if (overlay != null)
        {
            Destroy(overlay);
            overlay = null;
        }
    }

    public string GetPlacedPhotoID()
    {
        if (currentPhoto != null)
        {
            return currentPhoto.photoID;
        }
        else
        {
            return null;
        }
    }
}