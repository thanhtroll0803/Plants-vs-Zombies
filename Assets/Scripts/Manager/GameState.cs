using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameState : Singleton<GameState>
{
    [field: SerializeField] private GameObject gameplay;
    [field: SerializeField] private GameObject SelecptPlantUI;
    [field: SerializeField] private GameObject SelecptPlantInGameUI;
    [field: SerializeField] private List<LevelData> levels;
    [field: SerializeField] private bool isplay;
    [field: SerializeField] private bool playgameactive;
    [field: SerializeField] public int level;
    [field: SerializeField] public int speedgame { get; set; }
    [field: SerializeField] public int zombiekilled { get; set; }
    [field: SerializeField] public int zombiemax { get; set; }
    [field: SerializeField] public GameStateType gamestate { get; set; }



    [field: SerializeField] private Counttext counttext;

    void Start()
    {
        UIManager.Ins.OpenUI<CanvasMainMenu>();
    }
    public void OnInit(int level)
    {   speedgame = 1;
        zombiekilled = 0;
        playgameactive = true;
        this.level = level;
        gamestate = GameStateType.Ready;
        isplay = false;
        SelecptPlantUI.SetActive(true);
        SelecptPlantInGameUI.SetActive(true);
        InGameManager.Ins.Sun = 9999;
        PlantList.Ins.OnInit();
        PlantSelectManager.Ins.OnInit();

    }
    public void Count()
    {
        gamestate = GameStateType.Count;
        counttext.gameObject.SetActive(true);
    }
    public void Pause()
    {
        gamestate = GameStateType.Pause;
        // counttext.gameObject.SetActive(true);
    }

    void Update()
    {
        if (zombiekilled >= zombiemax && isplay == true)
        {
            gamestate = GameStateType.Win;
        }
        if (gamestate == GameStateType.Pause)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = speedgame;
        }
        if (isplay == true && gamestate == GameStateType.GameOver)
        {
            GameOver();
        }
        else if (playgameactive == true && gamestate == GameStateType.Win)
        {
            Reset();
            UIManager.Ins.OpenUI<CanvasVictory>();
        }
        ;
        if (!playgameactive) return;
        if (gamestate == GameStateType.Count)
        {
            counttext.gameObject.SetActive(true);

        }
        if (gamestate == GameStateType.Play)
        {
            if (!isplay)
            {   UIManager.Ins.OpenUI<CanvasGamePlay>();
                SelecptPlantUI.SetActive(false);
                gameplay.SetActive(true);
                DestroyAllZombies();
                DestroyAllPlants();
                SpawnWave.Ins.OnInit(levels[level - 1]);
                isplay = true;
            }
        }
        else
        {
            gameplay.SetActive(false);
        }
    }
    private void GameOver()
    {
        Reset();
        UIManager.Ins.OpenUI<CanvasFail>();
    }
    public void Reset()
    {
        zombiekilled = 0;
        isplay = false;
        playgameactive = false;
        DestroyAllZombies();
        DestroyAllPlants();
        SelecptPlantUI.SetActive(false);
        SelecptPlantInGameUI.SetActive(false);
         UIManager.Ins.CloseUI<CanvasGamePlay>();

    }
    public void DestroyAllZombies()
    {
        Debug.Log("des zombie");
        Zombies[] allZombies = FindObjectsOfType<Zombies>();
        foreach (Zombies zombie in allZombies)
        {
            Destroy(zombie.gameObject);
        }

        Debug.Log("Đã hủy " + allZombies.Length + "zombies");
    }
    public void DestroyAllPlants()
    {
        Debug.Log("des plant");
        Plants[] allplant = FindObjectsOfType<Plants>();
        foreach (Plants plant in allplant)
        {
            Destroy(plant.gameObject);
        }

        Debug.Log("Đã hủy " + allplant.Length + "plants");
    }
}
public enum GameStateType
{
    Count = 0,
    Ready = 1,
    Play = 2,
    Pause = 3,
    GameOver = 4,
    Win = 5,
    Menu = 6
}