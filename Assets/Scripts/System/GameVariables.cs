using System.Collections.Generic;

public static class GameVariables
{
    //名前管理({PLAYER_NAME}に置き換え)
    public static string　PlayerFirstName = ""; //下の名前
    public static string PlayerLastName = ""; //苗字
    public static string PlayerFullName => PlayerLastName + " " + PlayerFirstName; //フルネーム(読み取り専用)

    //調査パートでのステータス
    public static int RemainingChances = 3;
    public static int HintUsed = 0;
    public static List<string> FoundObjects = new(); //見つけたオブジェクトのID把握

    //ストーリー・進行
    public static string CurrentSceneName = "";

    //設定系
    public static bool UseVoice = true;

    //リセット
    public static void Reset()
    {
        PlayerFirstName = "";
        PlayerLastName = "";
        RemainingChances = 3;
        HintUsed = 0;
        FoundObjects.Clear();
        CurrentSceneName = "";
        UseVoice = true;
    }
}