using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class ClickManager : Singleton<ClickManager>
{
    [field: SerializeField] private LayerMask tileMask;
    [field: SerializeField] private LayerMask sunlayer;

    [field: SerializeField] public PlType type;
    [field: SerializeField] public int price { get; set; }
    [field: SerializeField] private Transform Tiles;
    [field: SerializeField] public bool Onbuy;
    [field: SerializeField] public bool canFusion;
    [field: SerializeField] public PlantSlot plantSlot;
    [field: SerializeField] private Plants[] plantObj;
    void OnEnable()
    {
        Clear();
    }
    private void Update()
    {   //hit dat cay

        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity, tileMask);
            Tile ti = hit.collider?.GetComponent<Tile>();

            if (hit.collider)
            {   //dat cay
                if (Onbuy && ti)
                {
                    if (!ti.haveplant)
                    {
                        ti.sr.enabled = false;
                        InsPl(ti);
                        ti.haveplant = true;
                    }
                    else
                    {
                        ti.sr.enabled = false;
                        Fusion(ti);
                        ti.haveplant = true;
                    }
                    Clear();
                }
                //xuc cay
                else if (type == PlType.slove && ti && ti.haveplant)
                {
                    ti.sr.enabled = false;
                    ti.haveplant = false;
                    Destroy(ti.transform.GetChild(0).gameObject);
                    Clear();
                }
            }

            //check slove
            // SloveClick slove = hit.collider?.GetComponent<SloveClick>();
            // if (slove != null)
            // {   Debug.Log("ClickSlove");
            //     slove.Click();
            // }
            //hit nhat sun
            RaycastHit2D hitsun = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity, sunlayer);
            if (hitsun.collider != null)
            {
                InGameManager.Ins.Sun += hitsun.collider.GetComponent<Sun>().GetPrice();
                hitsun.collider.GetComponent<Sun>().MoveAndDestroy();

            }
        }
    }
    public void Clear()
    {
        canFusion = false;
        plantSlot = null;
        ObjClick.Ins.haveclick = false;
        ClickManager.Ins.Onbuy = false;
        ClickManager.Ins.price = 0;
        ClickManager.Ins.type = PlType.None;

    }
    private void InsPl(Tile ti)
    {
        InGameManager.Ins.Sun -= ClickManager.Ins.price;
        plantSlot.Resetcooldown();
        switch (type)
        {
            case PlType.sunflower:
                {
                    Plants plants = Instantiate(plantObj[0], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);


                    break;
                }
            case PlType.peashooter:
                {
                    Plants plants = Instantiate(plantObj[1], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);
                    break;
                }
            case PlType.wallnut:
                {
                    Plants plants = Instantiate(plantObj[2], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);
                    break;
                }
        }

    }
    private void Fusion(Tile ti)
    {
        Plants Pl = ti.transform.GetChild(0).GetComponent<Plants>();
        switch (Pl.plType)
        {
            case PlType.wallnut:
                {
                    if (type != PlType.wallnut) break;
                    Plants plants = Instantiate(plantObj[3], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);
                    canFusion = true;
                }
                break;
            case PlType.sunflower:
                {
                    if (type != PlType.sunflower) break;
                    Plants plants = Instantiate(plantObj[4], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);
                    canFusion = true;
                }
                break;
            case PlType.peashooter:
                {
                    if (type != PlType.peashooter) break;
                    Plants plants = Instantiate(plantObj[5], ti.transform.position, Quaternion.identity);
                    plants.gameObject.transform.SetParent(ti.transform, true);
                    canFusion = true;
                }
                break;
        }
        if (canFusion)
        {
            InGameManager.Ins.Sun -= ClickManager.Ins.price;
            plantSlot.Resetcooldown();
            Destroy(ti.transform.GetChild(0).gameObject);
        }
    }
}