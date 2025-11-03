using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasMainMenu : UICanvas
{
    public void PlayButton()
    {
      
        Debug.Log("caaaaaaaaaaaaaaaaaaaaaaa");
        CloseDirectly();
        GameState.Ins.OnInit(1);
        
        //gamepause
        
        //LevelManager.Ins.gameState=GameState.start;
    }
}
