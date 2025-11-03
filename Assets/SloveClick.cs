using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class SloveClick : MonoBehaviour
{
    [field: SerializeField] private SpriteRenderer sr;
    private void OnMouseDown()
    {
        if (ObjClick.Ins.haveclick && ClickManager.Ins.type == PlType.slove)
        {
            ClickManager.Ins.Clear();
            return;
        }
        Debug.Log("ClickSlove");
        ClickManager.Ins.Clear();
        ObjClick.Ins.haveclick = true;
        ObjClick.Ins.sr.sprite = sr.sprite;
        ClickManager.Ins.type = PlType.slove;
    }
}
