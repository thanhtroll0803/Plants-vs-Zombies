using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private float time{get;set;}
    [SerializeField] private int level { get; set; }
    [SerializeField] private Map maptype { get; set; }
}
public enum Map
{
    Day=0,
    Night=1,
    Pool=2,
    Fog=3,
    Roof=4,
    RoofNight=5,

}
