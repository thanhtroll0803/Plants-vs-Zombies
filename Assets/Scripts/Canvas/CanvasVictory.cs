using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasVictory : UICanvas
{
    public void RestartButton()
    {
        CloseDirectly();
        GameState.Ins.OnInit(GameState.Ins.level);
       // LevelManager.Ins.gameState = GameState.start;
    }
    public void ContinueButton()
    {
        CloseDirectly();
        GameState.Ins.OnInit(GameState.Ins.level+1);
       // LevelManager.Ins.gameState = GameState.start;
    }
    public void QuitButton()
    {
        CloseDirectly();
          GameState.Ins.Reset();
       // LevelManager.Ins.gameState = GameState.pause;
        //GridManager.Ins.OnDespawn();
        //AudioManager.Instance.PlayMusic(AudioManager.Instance.menuMusic);
        UIManager.Ins.CloseUI<CanvasGamePlay>();
        UIManager.Ins.OpenUI<CanvasMainMenu>();
    }
}
