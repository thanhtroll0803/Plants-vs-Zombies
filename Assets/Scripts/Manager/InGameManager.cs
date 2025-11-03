using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InGameManager : Singleton<InGameManager>
{
    [field: SerializeField] public int Sun { get; set; }
    [field: SerializeField] TextMeshProUGUI textSun;
    private void Start()
    {
       
        
    }
    public void Clear()
    {
        Sun = 0;
    }
    private void Update()
    {
        textSun.text = Sun+"";
    }

}
