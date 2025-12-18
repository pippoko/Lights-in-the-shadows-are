using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public bool isDialogueOnly = false;//ダイアログのみのシーンかどうか
    public bool isResearchMode = false; //リサーチモードかどうか

    [Header("UI")]
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public GameObject dialoguePanel;

    [Header("キャラ表示")]
    public CharacterDisplay characterDisplay;

    private List<DialogueLine> currentLines;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool isDialogueActive = false;
    private bool waitingForInput = false;
    private Coroutine typingCoroutine;
    private DialogueLine currentLine;
    private bool isAutoMode = false; //オートモードかどうか
    private Coroutine autoAdvanceCoroutine; //オートモードの進行用コルーチン

    [SerializeField] private GameObject continueIcon; //テキスト表示終了後の完了アイコン設定

    [Header("エフェクト系")]
    private DialogueEffectController effectController;
    public PhotoDisplayController photoDisplayController;
    public ProgressTracker progressTracker;
    private BGMManager bgmManager;
    private SEManager seManager;  
    private ChoiceManager choiceManager;

    public static event Action DialogueEnded;

    private string currentObjectName;
    private string currentBranchID = ""; //現在のブランチID

    [Header("オートボタンの設定")]
    public Button autoButton;
    public Image autoButtonImage;
    public Sprite autoButton_ON;
    public Sprite autoButton_OFF;

    [Header("ダイアログのみの場合の設定")]
    public string csvFileName = "Dialogue"; //ダイアログのみの場合のCSVファイル名
    public string fallbackSceneName = "MainMenu"; //ダイアログのみの場合のフォールバックシーン

    public static DialogueManager Instance { get; private set; }
    void Awake()
    {
        // シングルトンインスタンスを取得
        effectController = DialogueEffectController.Instance;
        bgmManager = BGMManager.Instance;
        seManager = SEManager.Instance;
        choiceManager = ChoiceManager.Instance; 

        if (bgmManager == null)
            Debug.LogError("BGMManager not found!");
        if (seManager == null)
            Debug.LogError("SEManager not found!");

        SceneManager.activeSceneChanged += OnSceneChanged;

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        nameText.gameObject.SetActive(false);
        dialogueText.gameObject.SetActive(false);
        dialoguePanel.SetActive(false);
        continueIcon.SetActive(false);

        //ダイアログのみのシーンの場合、CSVファイルを読み込んでダイアログを開始する
        if (isDialogueOnly == true)
        {
            List<DialogueLine> lines = DialogueLoader.LoadDialogueFromCSV(csvFileName);
            StartDialogue(lines, csvFileName);
        }
    }
    void Update()
    {
        if (!isDialogueActive) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isDialogueOnly && EventSystem.current.IsPointerOverGameObject())
            {
                // UI上でクリックされた場合は何もしない
                return;
            }

            if (isTyping)
            {
                CompleteTyping();
                SEManager.Instance.PlaySE("Enter");
            }
            else if (waitingForInput)
            {
                ShowNextLine();
                SEManager.Instance.PlaySE("Enter");
            }
        }
    }

    //ダイアログを開始する関数  
    public void StartDialogue(List<DialogueLine> lines, string objectName = null)
    {
        currentLines = lines;
        currentLineIndex = 0;
        dialoguePanel.SetActive(true);
        isDialogueActive = true;

        if (isResearchMode)
        {
            currentObjectName = objectName;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetInputEnabled(false);
            }
            else
            {
                Debug.LogError("GameManagerが見つかりません。ダイアログ開始時に入力を無効にできません。");
            }
        }
        continueIcon.SetActive(false);
        effectController.SetDialogueMode();

        ShowNextLine();
    }

    //オートモードオンオフの関数
    public void ToggleAutoMode()
    {
        isAutoMode = !isAutoMode;
        if (isAutoMode)
        {
            autoButtonImage.sprite = autoButton_ON;
            if (waitingForInput)
            {
                ShowNextLine();
                SEManager.Instance.PlaySE("Enter");
            }
        }
        else
        {
            autoButtonImage.sprite = autoButton_OFF;
        }
        Debug.Log("オートモード: " + (isAutoMode ? "ON" : "OFF"));
    }

    //オートモードの進行を自動で行うコルーチン
    IEnumerator AutoAdvance()
    {
        yield return new WaitForSeconds(2f);
        ShowNextLine();
        SEManager.Instance.PlaySE("Enter");

    }

    //次の行を表示する関数
    void ShowNextLine()
    {
        continueIcon.SetActive(false);

        //currentLineIndexが最後まで読み切られたら終了させる
        if (currentLineIndex >= currentLines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentLines[currentLineIndex];

        //エフェクト処理
        switch (line.Effect)
        {
            default:
                break;
        }

        //BGMの再生
        if (!string.IsNullOrEmpty(line.BGM))
        {
            if (line.BGM == "stop")
            {
                BGMManager.Instance.StopBGM();
            }
            else
            {
                //BGMの再生
                if (bgmManager != null)
                {
                    bgmManager.PlayBGM(line.BGM);
                }
                else
                {
                    Debug.LogError("BGMManagerが見つかりません。BGMの再生に失敗しました。");
                }
            }
        }
        //SEの再生
        if (!string.IsNullOrEmpty(line.SE))
        {
            SEManager.Instance.PlaySE(line.SE);
        }

        //選択肢などの分岐処理
        if (!string.IsNullOrEmpty(line.BranchID))
        {
            if (line.BranchID == "select")
            {
                ShowChoices();
                return;
            }
            else if (line.BranchID != currentBranchID)
            {
                // ブランチが異なる場合の処理
            }
        }

        //スチルの表示
        if (!string.IsNullOrEmpty(line.Still))
        {
            StillDisplayController.Instance.ShowStill(line.Still);
        }

        nameText.gameObject.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        nameText.text = line.Name;

        characterDisplay.UpdateCharacters(line);
        characterDisplay.HighlightCharacter(line.Name);
        

        //タイプライター風のテキスト表示開始
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        
        typingCoroutine = StartCoroutine(TypeText(line.Text));
        currentLine = line; //現在行を記録させておく

        currentLineIndex++;
    }

    //タイピング風文字表示の関数
    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.04f); //テキスト1文字ごとの表示速度
        }

        //テキストの表示完了！！
        isTyping = false;
        waitingForInput = true;
        continueIcon.SetActive(true);

        if (isAutoMode)
        {
            if (autoAdvanceCoroutine != null)
                StopCoroutine(autoAdvanceCoroutine);
            autoAdvanceCoroutine = StartCoroutine(AutoAdvance());
        }
    }

    //文章出力中にボタンが押されたら、入力中のテキストを全て表示させる関数
    void CompleteTyping()
    {
        if(typingCoroutine != null)
        StopCoroutine(typingCoroutine);

        dialogueText.text = currentLine.Text;
        isTyping = false;
        if (!waitingForInput)
        {
            waitingForInput = true;
            continueIcon.SetActive(true);
        }
    }

    //選択肢を表示する関数
    void ShowChoices()
    {
        List<DialogueLine> choices = new List<DialogueLine>();
        for (int i = currentLineIndex; i < currentLines.Count; i++)
        {
            if (currentLines[i].BranchID == "select")
            {
                choices.Add(currentLines[i]);
            }
            else
            {
                break;
            }
        }

        choiceManager.ShowChoices(choices);
    }

    public void OnChoiceSelected(string JumpTo)
    {
        currentBranchID = JumpTo;

        for (int i = 0; i < currentLines.Count; i++)
        {
            if (currentLines[i].BranchID == JumpTo)
            {
                currentLineIndex = i;
                ShowNextLine();
                return;
            }
        }
    }

    public void SkipDialogue()
    {
        if (!isDialogueActive) return;

        Debug.Log("🟡 ダイアログをスキップします");

        if (isTyping)
        {
            CompleteTyping();
        }

        currentLineIndex = currentLines.Count; //全ての行を読み終えたことにする

        isAutoMode = false; //オートモードをオフにする
        if (autoAdvanceCoroutine != null)
        {
            StopCoroutine(autoAdvanceCoroutine);
        }

        EndDialogue();
    }

    void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    //シーンが変更されたときにダイアログを終了する
    private void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        // シーンが変更されたときにダイアログを終了する
        if (isDialogueActive)
        {
            Debug.Log($"📦 ダイアログを中断してシーンを移動します。{oldScene.name} -> {newScene.name}");
            SkipDialogue();
        }
    }

    //ダイアログを終了させる
    void EndDialogue()
    {
        if (isResearchMode == true)
        {
            Debug.Log("📣 Dialogue終了 Dialogue関連のアイテムを全てFalseにし、再び操作可能にする");

            photoDisplayController.HidePhoto();
            characterDisplay.ClearAllCharacters();
            effectController.EndDialogueMode();
            isTyping = false;
            waitingForInput = false;
            dialoguePanel.SetActive(false);
            isDialogueActive = false;
            continueIcon.SetActive(false);
            dialogueText.gameObject.SetActive(false);
            nameText.gameObject.SetActive(false);
            autoButton.gameObject.SetActive(false);

            GameManager.Instance.SetInputEnabled(true);
            DialogueEnded?.Invoke();
            if (!string.IsNullOrEmpty(currentObjectName))
            {
                ProgressTracker tracker = FindObjectOfType<ProgressTracker>();
                if (tracker != null)
                    tracker.AddItem(currentObjectName);
            }

            Debug.Log("☑️ 全てのEndDialogue内の処理が完了しました");
        }
        //ダイアログのみのシーンの場合、フォールバックシーンに遷移する
        else if (isDialogueOnly == true)
        {
            Debug.Log("📣 Dialogue終了 ダイアログのみのシーンのため、フォールバックシーンに遷移します");
            if (!string.IsNullOrEmpty(fallbackSceneName))
            {
                SceneManager.LoadScene(fallbackSceneName);
            }
            else
            {
                Debug.LogError("ダイアログのみのシーンですが、fallbackSceneNameが設定されていません");
            }
        }
        else
        {
            Debug.Log("📣 Dialogue終了 通常のダイアログ終了処理を行います");
        }

    }
}