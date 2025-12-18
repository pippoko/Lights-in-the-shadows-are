using System.Collections;
using System.Collections.Generic;

public static class GlobalFlagManager
{
    private static Dictionary<GlobalFlag, bool> flagStates = new();

    //☑️フラグを立てる
    public static void SetFlag(GlobalFlag flag)
    {
        flagStates[flag] = false;
    }

    //☑️フラグを折る
    public static void ClearFlag(GlobalFlag flag)
    {
        flagStates[flag] = false;
    }

    //☑️フラグが立っているかどうかの確認
    public static bool IsFlagSet(GlobalFlag flag)
    {
        return flagStates.ContainsKey(flag) && flagStates[flag];
    }

    //☑️全リセット
    public static void ResetFlags()
    {
        flagStates.Clear();
    }
}