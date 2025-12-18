using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CharacterPrefabEntry
{
    public string characterName;
    public GameObject prefab; 
}
public class CharacterDisplay : MonoBehaviour
{
    [Header("表示位置（アンカー）")]
    public Transform left1Anchor;
    public Transform left2Anchor;
    public Transform centerAnchor;
    public Transform right1Anchor;
    public Transform right2Anchor;

    //置かれたprefabのデータを保管するためのGameObject
    private GameObject Left1Character;
    private GameObject Left2Character;
    private GameObject CenterCharacter;
    private GameObject Right1Character;
    private GameObject Right2Character;

    [SerializeField] private List<CharacterPrefabEntry> characterPrefabs;
    private Dictionary<string, GameObject> activeCharacters = new();
    private Dictionary<DisplaySlot, GameObject> currentCharacters = new();

    public void UpdateCharacters(DialogueLine line)
    {
        UpdateCharacterSlot(DisplaySlot.Left1, line.Left1Character, line.Left1Expression);
        UpdateCharacterSlot(DisplaySlot.Left2, line.Left2Character, line.Left2Expression);
        UpdateCharacterSlot(DisplaySlot.Center, line.CenterCharacter, line.CenterExpression);
        UpdateCharacterSlot(DisplaySlot.Right1, line.Right1Character, line.Right1Expression);
        UpdateCharacterSlot(DisplaySlot.Right2, line.Right2Character, line.Right2Expression);
    }

    private void UpdateCharacterSlot(DisplaySlot slot, string characterName, string expression)
    {
        Transform anchor = GetAnchor(slot);
        if (anchor == null) return;

        //表示を消す場合
        if (string.IsNullOrEmpty(characterName))
        {
            if (currentCharacters.ContainsKey(slot))
            {
                Destroy(currentCharacters[slot]);
                currentCharacters.Remove(slot);
            }
            return;
        }

        //既に同じキャラがいれば再利用
        if (currentCharacters.TryGetValue(slot, out GameObject currentChar) && currentChar.name == characterName)
        {
            UpdateExpression(currentChar, characterName, expression, slot);
            return;
        }

        //別キャラクターなら入れ替える
        if (currentChar != null)
        {
            Destroy(currentChar);
            currentCharacters.Remove(slot);
        }

        GameObject prefab = Resources.Load<GameObject>($"Characters/{characterName}");
        if (prefab == null)
        {
            Debug.LogWarning($"キャラプレファブが見つかりません: {characterName}");
            return;
        }

        //比率調整
        RectTransform rect = prefab.GetComponent<RectTransform>();

        rect.SetParent(anchor, false);
        rect.localScale = Vector3.one;
        rect.anchoredPosition = Vector2.zero;
        rect.localRotation = Quaternion.identity;

        GameObject newChar = Instantiate(prefab, anchor);
        newChar.name = characterName;
        currentCharacters[slot] = newChar;

        //yOffsetの適用
        CharacterBehaviour behaviour = newChar.GetComponent<CharacterBehaviour>();
        if (behaviour != null)
        {
            RectTransform rt = newChar.GetComponent<RectTransform>();
            Vector2 anchored = rt.anchoredPosition;
            anchored.y += behaviour.yOffset;
            rt.anchoredPosition = anchored;
        }
        else
        {
            Debug.LogWarning($"CharacterBehaviourが見つかりません: {characterName}");
        }

        UpdateExpression(newChar, characterName, expression, slot);
    }

    private void UpdateExpression(GameObject character, string characterName, string expression, DisplaySlot slot)
    {
        Image img = character.GetComponentInChildren<Image>();
        string spritePath = $"Characters/{characterName}/{expression}";
        Sprite newSprite = Resources.Load<Sprite>(spritePath);

        if (newSprite != null && img != null)
        {
            img.sprite = newSprite;
        }
        else
        {
            Debug.LogWarning($"Spriteが見つかりません: {spritePath}");
        }
    }

    private Transform GetAnchor(DisplaySlot slot)
    {
        return slot switch
        {
            DisplaySlot.Left1 => left1Anchor,
            DisplaySlot.Left2 => left2Anchor,
            DisplaySlot.Center => centerAnchor,
            DisplaySlot.Right1 => right1Anchor,
            DisplaySlot.Right2 => right2Anchor,
            _ => null
        };
    }

    //話しているキャラクター以外を暗くする
    public void HighlightCharacter(string speakerName)
    {
        foreach (var kvp in currentCharacters)
        {
            GameObject charobj = kvp.Value;
            bool isSpeaker = charobj.name == speakerName;

            Image overlay = charobj.GetComponentInChildren<CharacterBehaviour>()?.overlayImage;
            if (overlay != null)
            {
                overlay.enabled = !isSpeaker;
            }
        }
    }

    //全てのキャラクターをクリアする関数
    public void ClearAllCharacters()
    {
        foreach (var kvp in currentCharacters)
        {
            Destroy(kvp.Value);
        }
        currentCharacters.Clear();
    }

    //どこに立ち絵を出すか
    public enum DisplaySlot { Left1, Left2, Center, Right1, Right2 }
    //キャラクターの見た目の向きを取得する
    public enum FacingDirection { Left, Right }
}