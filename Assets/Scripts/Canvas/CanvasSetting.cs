using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasSetting : UICanvas
{
    public void ResumeButton()
    {
        CloseDirectly();
        GameState.Ins.gamestate = GameStateType.Play;
    }

    public void RestartButton()
    {     CloseDirectly();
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
