using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    //探索可能数の上限　ユーザーデータからも変更できるようにする。
    public int remaingChances = 3;
    public TMP_Text hintText;

    public Object nextSceneAsset;
    public string fallbackSceneName;
    public StrangeObject[] strangeObjects;

    [SerializeField] private bool inputEnabled = true;

    //エフェクト達
    public FlashEffect flashEffect;
    public PhotoDisplayController photoDisplayController;

    //全てのものが発見できたかどうか
    private bool allFound = false;
    private bool transitionStarted = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        hintText.text = "";
        strangeObjects = FindObjectsOfType<StrangeObject>();
    }

    //「証拠」オブジェクトが選択される
    public void OnCorrectSelection(StrangeObject foundObj)
    {
        Debug.Log("正解！");
        flashEffect.PlayFlash();

        if (foundObj.photoSprite != null)
        {
            photoDisplayController.ShowPhoto(foundObj.photoSprite);
        }

        List<DialogueLine> lines = DialogueLoader.LoadDialogueFromCSV(foundObj.csvFileName);

        //csvが読み込めていたら、DialogueManagerのStartDialogueを開始させる。
        if (lines != null && lines.Count > 0)
        {
            DialogueManager.Instance.StartDialogue(lines, foundObj.objectName);
            Debug.Log("☑️ DialogueManagerのStartDialogueを呼び出しました");
        }
        else
        {
            Debug.LogWarning("セリフが読み込めなかったため、ダイアログは開始しませんでした。");
        }

        Debug.Log($"☑️ 読み込んだセリフ数: {lines.Count}");

        //進捗ログ
        int foundCount = strangeObjects.Count(obj => obj.isFound);
        int totalCount = strangeObjects.Length;
        Debug.Log($"🔍 発見済オブジェクト : {foundCount} / {totalCount}");

        CheckAllFound();
    }

    //オブジェクトが選択されない
    public void OnWrongSelection()
    {
        //いったん処理を無視。追々再設計。
        return;

        remaingChances--;
        Debug.Log($"ミス！残り探索可能な回数は{remaingChances}回");

        if (remaingChances == 2 || remaingChances == 1)
        {
            ShowHint();
        }
        else if (remaingChances <= 0)
        {
            Debug.Log("🚩探索可能上限に達しました");
            hintText.text = "お疲れ、よく頑張ったね。あとはあたしに任せて。";
        }
    }

    void ShowHint()
    {
        //いったん処理を無視。追々再設計。
        return;

        var unfound = strangeObjects
            .Where(obj => obj != null && !obj.isFound)
            .OrderBy(obj => obj.hintPriority)
            .ToList();

        if (unfound.Count == 0)
        {
            hintText.text = "怪しいところは全部見つけてる。大丈夫だよ。";
            return;
        }

        StrangeObject hintTarget = unfound[0];
        hintText.text = $"「{hintTarget.hintText}」";
    }

    //全てが見つけられていたら、執筆シーンに移動する
    private void CheckAllFound()
    {
        if(!allFound && strangeObjects.All(obj => obj.isFound))
        {
            allFound = true;
            Debug.Log("☑️ 全てのオブジェクトが見つかりました！ダイアログ終了後にシーン遷移！");
            SaveFoundObjects();
            DialogueManager.DialogueEnded += OnDialogueEnded;
        }
    }

    private void OnDialogueEnded()
    {
        if(!transitionStarted)
        {
            transitionStarted = true;
            DialogueManager.DialogueEnded -= OnDialogueEnded;
            
            if(allFound = true)
            {
                StartCoroutine(DelayedSceneTransition());
            }
        }
    }

    //シーン遷移！
    private IEnumerator DelayedSceneTransition()
    {
        yield return new WaitForSeconds(1.0f);
        
    #if UNITY_EDITOR
        if(nextSceneAsset != null)
        {
            string scenePath = UnityEditor.AssetDatabase.GetAssetPath(nextSceneAsset);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            SceneManager.LoadScene(sceneName);
        }
        else if (!string.IsNullOrEmpty(fallbackSceneName))
        {
            Debug.LogWarning("エディタ内ですが、fallbackSceneNameを使用して遷移します");
            SceneManager.LoadScene(fallbackSceneName);
        }
        else
        {
            Debug.LogError("次のシーンが設定されていません（エディタモード）");
        }
    #else
        if(!string.IsNullOrEmpty(fallbackSceneName))
        {
            SceneManager.LoadScene(fallbackSceneName);
        }
        else
        {
            Debug.LogError("ビルド用に fallbackSceneNameを指定してください");
        }
    #endif
    }

    //今調査パートで見つけられたものをEventHolderへ保存させる
    private void SaveFoundObjects()
    {
        EventHolder.collectedObjects.Clear();

        foreach (var obj in strangeObjects)
        {
            if (obj.isFound)
            {
                EventHolder.collectedObjects.Add(obj.ToData());
            }
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }
    public bool IsInputEnabled()
    {
        return inputEnabled;
    }
}
