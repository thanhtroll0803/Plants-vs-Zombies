using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasGamePlay : UICanvas
{
    public void SettingButton()
    {
        UIManager.Ins.OpenUI<CanvasSetting>();
        GameState.Ins.Pause() ;
    }
}
