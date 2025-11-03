using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasFail : UICanvas
{
    public void RestartButton()
    {
        CloseDirectly();
         GameState.Ins.OnInit(GameState.Ins.level);
    }
    public void QuitButton()
    {
        CloseDirectly();
         GameState.Ins.Reset();
        //GridManager.Ins.OnDespawn();
        //AudioManager.Instance.PlayMusic(AudioManager.Instance.menuMusic);
        UIManager.Ins.CloseUI<CanvasGamePlay>();
        UIManager.Ins.OpenUI<CanvasMainMenu>();
    }
}
