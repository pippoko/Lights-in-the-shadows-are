using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DialogueEffectController : MonoBehaviour
{
    public Volume globalVolume;

    private DepthOfField dof;
    private ColorAdjustments colorAdjustments;

    public static DialogueEffectController Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        globalVolume.profile.TryGet(out dof);
        globalVolume.profile.TryGet(out colorAdjustments);
    }

    public void ClearEffect()
    {
        //ぼかし以外のエフェクトを全てfalseにする。
    }

    public void SetDialogueMode()
    {
        Debug.Log("☑️ DialogueEffectController から SetDialogueMode が呼び出されました");
        if (dof != null) dof.active = true;
    }

    public void EndDialogueMode()
    {
        Debug.Log("☑️ DialogueEffectController から EndDialogueMode が呼び出されました");
        //ぼかしを含めた全てのエフェクトをfalseにする。
        if (dof != null) dof.active = false;
    }
}
