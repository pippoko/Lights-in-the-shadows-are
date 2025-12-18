using System.Collections.Generic;
using UnityEngine;

//Resource内のCSVファイルを読み込むためのスクリプト
public static　class DialogueLoader
{
    //プレイヤー名の読み取り
    private static string ReplaceVariables(string input)
    {
        return input
            .Replace("{PLAYER_NAME}", GameVariables.PlayerLastName + " " + GameVariables.PlayerFirstName)
            .Replace("{PLAYER_FIRST}", GameVariables.PlayerFirstName)
            .Replace("{PLAYER_LAST}", GameVariables.PlayerLastName);
    }

    //CSVからダイアローグを読み取るためのスクリプト
    public static List<DialogueLine> LoadDialogueFromCSV(string fileName)
    {
        List<DialogueLine> lines = new List<DialogueLine>();

        //Resource/内のCSVファイルを読み込む
        TextAsset csv = Resources.Load<TextAsset>($"Dialogues/{fileName}");
        if(csv == null)
        {
            Debug.LogError($"CSVファイルが見つかりません: {fileName}");
            return lines;
        }

        string[] rows = csv.text.Split(new[] { "\n" }, System.StringSplitOptions.RemoveEmptyEntries);

        for(int i = 1; i < rows.Length; i++)
        {
            string[] cols = rows[i].Split(',');

            if(cols.Length < 12) continue;

            string name = ReplaceVariables(cols[0].Trim());
            string text = ReplaceVariables(cols[1].Trim());
            string left1Char = cols[2].Trim();
            string left2Char = cols[3].Trim();
            string centerChar = cols[4].Trim();
            string right1Char = cols[5].Trim();
            string right2Char = cols[6].Trim();
            string left1Expr = cols[7].Trim();
            string left2Expr = cols[8].Trim();
            string centerExpr = cols[9].Trim();
            string right1Expr = cols[10].Trim();
            string right2Expr = cols[11].Trim();
            string effect = cols[12].Trim();
            string bgm = cols[13].Trim();
            string se = cols[14].Trim();
            string still = cols[15].Trim();
            string branchID = cols[16].Trim();
            string jumpTo = cols[17].Trim();

            DialogueLine line = new DialogueLine
            {
                Name = name,
                Text = text,
                Left1Character = left1Char,
                Left2Character = left2Char,
                CenterCharacter = centerChar,
                Right1Character = right1Char,
                Right2Character = right2Char,
                Left1Expression = left1Expr,
                Left2Expression = left2Expr,
                CenterExpression = centerExpr,
                Right1Expression = right1Expr,
                Right2Expression = right2Expr,
                Effect = effect,
                BGM = bgm,
                SE = se,
                Still = still,
                BranchID = branchID,
                JumpTo = jumpTo
            };

            lines.Add(line);
        }

        return lines;
    }
}