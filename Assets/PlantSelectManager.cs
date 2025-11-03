using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantSelectManager : Singleton<PlantSelectManager>
{
    [field: SerializeField] private List<PlantSlot> plantSlots;

    public void OnInit()
    {
        ClearAllChildren();
    }

    public bool HavePlant(PlType type)
    {
        foreach (PlantSlot item in plantSlots)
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
        foreach (PlantSlot item in plantSlots)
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
            plantSlots.Add(plantSlot);
        }
    }
    public void removePlant(PlantSlot plantSlot)
    {
        if (HavePlant(plantSlot))
        {
            plantSlots.Remove(plantSlot);
        }
    }
    public Vector3 GetNextSlotWorldPos()
    {

        GameObject temp = new GameObject("TempSlot");
        RectTransform tempRect = temp.AddComponent<RectTransform>();
        tempRect.SetParent(this.transform, false);
        Canvas.ForceUpdateCanvases();
        Vector3 worldPos = tempRect.position;
        DestroyImmediate(temp);

        return worldPos;
    }
    public void ClearAllChildren()
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
        {

            Destroy(transform.GetChild(i).gameObject);
        }
    }

}
