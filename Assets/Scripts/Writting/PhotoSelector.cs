using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PhotoSelector : MonoBehaviour
{
    [SerializeField]public Transform contentParent;
    [SerializeField]public GameObject photoImagePrefab;

    void Start()
    {
        GeneratePhotoImage();
    }

    void GeneratePhotoImage()
    {
        foreach (var photoData in EventHolder.collectedObjects)
        {
            if (photoData.photo == null) continue;

            GameObject photoObj = Instantiate(photoImagePrefab, contentParent);
            Image image = photoObj.GetComponentInChildren<Image>();
            image.sprite = photoData.photo;

            PhotoDraggable draggable = photoObj.GetComponent<PhotoDraggable>();
            if (draggable != null)
            {
                draggable.photoSprite = photoData.photo;
                draggable.photoID = photoData.objectID;
            }
            else
            {
                Debug.LogWarning("PhotoDraggble がプレハブにアタッチされていません！");
            }
        }
    }
}