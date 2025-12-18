using UnityEngine;
using UnityEngine.UI;

public class CharacterView : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    public void SetSprite(Sprite sprite)
    {
        characterImage.sprite = sprite;
        characterImage.enabled = sprite != null;
    }

    public void SetVisibility(bool visible)
    {
        characterImage.enabled = visible;
    }

    public void SetFlip(bool faceLeft)
    {
        Vector3 scale = characterImage.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceLeft ? 1 : -1);
        characterImage.transform.localScale = scale;
    }
}