using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlantList : Singleton<PlantList>
{
    [field: SerializeField] private List<PlantSlot> plantList;
    [field: SerializeField] private PlantSlot plantSlotsPrefab;
    [field: SerializeField] CanvasGroup myUIGroup;
    private float time = 3.5f;


    public void OnInit()
    {   ClearAllChildren();
        myUIGroup.alpha = 1f;
        // sr = this.GetComponent<SpriteRenderer>();
        for (int i = 0; i < 30; i++)
        {
            PlantSlot slot = Instantiate(plantSlotsPrefab);
            slot.name = "PlantSlot" + i;
            slot.OnInit(50, (PlType)(i % 3));
            slot.transform.SetParent(this.transform, false);
            plantList.Add(slot);
        }
    }
    public void ClearAllChildren()
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
        {

            Destroy(transform.GetChild(i).gameObject);
        }
    }
    public bool HavePlant(PlType type)
    {
        foreach (PlantSlot item in plantList)
        {
            if (item != null && item.GetPlantType() == type)
            {
                return true;
            }
        }
        return false;
    }
    public bool HavePlant(PlantSlot plantSlot)
    {
        foreach (PlantSlot item in plantList)
        {
            if (item != null && item == plantSlot)
            {
                return true;
            }
        }
        return false;
    }
    public void addPlant(PlantSlot plantSlot)
    {
        if (!HavePlant(plantSlot))
        {
            plantList.Add(plantSlot);
        }
    }
    public void removePlant(PlantSlot plantSlot)
    {
        if (HavePlant(plantSlot))
        {
            plantList.Remove(plantSlot);
        }
    }

    public Vector3 GetNextSlotWorldPos(PlantSlot plant)
    {

        GameObject temp = plant.clone;
        RectTransform tempRect = temp.GetComponent<RectTransform>();
        Vector3 worldPos = tempRect.position;

        return worldPos;
    }
    public void ButtonStart()
    {
        myUIGroup.DOFade(0, 0.5f).OnComplete(() => GameState.Ins.Count());

    }

}
