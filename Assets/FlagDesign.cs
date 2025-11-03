using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlagDesign : Singleton<FlagDesign>
{
    [field: SerializeField] private Image imgFill;
    [field: SerializeField] private GameObject Flag;
    private float time;
    private float timeMax;
    public void OnInit(List<ZombieWave> zombieWave, float timeMax)
    {
        this.timeMax = timeMax;
        time = 0f;
        imgFill.fillAmount = 0f;
        foreach (ZombieWave zw in zombieWave)
        {
            Vector3 pos =  new Vector3((zw.timeSpawn / timeMax) * imgFill.rectTransform.sizeDelta.x, 0, 0)+new Vector3(492,-418,0);//
            GameObject flag = Instantiate(Flag,transform);
            flag.transform.localPosition = pos;
            flag.SetActive(true);
        }
    }

    void Update()
    {
        time += Time.deltaTime;
        imgFill.fillAmount = time / timeMax;
    }
}
