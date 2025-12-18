using System.Collections;
using System.Collections.Generic;

//ゲーム全体、調査ゲームでのイベント管理
public static class EventHolder
{
    //☆調査ゲーム中の情報管理
    //取得したStrangeObjectの保存
    public static List<StrangeObjectData> collectedObjects = new();
    //調査ゲーム中で通過したイベントについて→執筆時のメモ内容に反映
    public static HashSet<string> investigationFlags = new();

    //☆ゲーム全体でのフラグ管理
    public static HashSet<string> globalFlags = new();

    //調査ゲーム中のオブジェクト、フラグのリセット
    public static void ClearInvestigationData()
    {
        collectedObjects.Clear();
        investigationFlags.Clear();
    }

    //全体フラグをクリア(データ削除など)
    public static void ClearAll()
    {
        ClearInvestigationData();
        globalFlags.Clear();
    }
}
