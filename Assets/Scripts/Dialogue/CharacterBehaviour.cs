using UnityEngine;
using UnityEngine.UI;

//各キャラクタープレファブごとにアタッチするスクリプト。各キャラクターのプレファブにおいての、表情データ管理用。
public class CharacterBehaviour : MonoBehaviour
{
    //黒のオーバーレイ用画像
    public Image overlayImage;
    [SerializeField] private Image characterImage;
    private string characterName;
    public Sprite[] expressions;

    [Header("身長差用のオフセット")]
    public float yOffset = 0f;

    public void Initialize(string name)
    {
        characterName = name;
        gameObject.name = name;
    }

    public void SetExpression(Sprite sprite)
    {
        if(characterImage != null && sprite != null)
        {
            characterImage.sprite = sprite;
            characterImage.SetNativeSize();
        }
    }

    public void SetVisivble(bool visible)
    {
        gameObject.SetActive(visible);
    }

    public string GetCharacterName()
    {
        return characterName;
    }
}