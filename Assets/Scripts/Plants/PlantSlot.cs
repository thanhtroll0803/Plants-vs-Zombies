using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlantSlot : MonoBehaviour
{
    [field: SerializeField] private int price { get; set; }
    [field: SerializeField] private Image icon;
    [field: SerializeField] private bool islock;
    [field: SerializeField] private PlType type;
    [field: SerializeField] private SpriteList spriteList;
    [field: SerializeField] private TextMeshProUGUI priceText;
    [field: SerializeField] public GameObject clone;
    [field: SerializeField] private float cooldown;
    [field: SerializeField] private float time;

    // [field: SerializeField] private SpriteRenderer image;
    public void OnInit(int price, PlType type)
    {
        this.price = price;
        this.type = type;
        SetSprite(this.type);
        priceText.text = this.price + "";
        SetCooldown();
        this.time = cooldown;
    }
    private void SetCooldown()
    {
        switch (this.type)
        {
            case PlType.sunflower:
                cooldown = 7f;
                break;
            case PlType.peashooter:
                cooldown = 5f;
                break;
            case PlType.wallnut:
                cooldown = 15f;
                break;
            default:
                break;
        }

    }
    public void Resetcooldown()
    {
        time = 0;
        icon.fillAmount = 0;
    }
    void Update()
    {
        if (time < cooldown)
        {
            icon.color = Color.gray;
            time += Time.deltaTime;
            float ratio = time / cooldown;
            icon.fillAmount = ratio;
        }
        else
        {
            icon.color = Color.white;
            icon.fillAmount = 1;
        }
    }
    public void Click()
    {
        if (GameState.Ins.gamestate == GameStateType.Ready)
        {  // Debug.Log("ClickPlant");

            if (PlantList.Ins.HavePlant(this))
            {
                //lay pos mơi
                Vector3 posNew = PlantSelectManager.Ins.GetNextSlotWorldPos();
                //di chuyen den pos moi
                transform.DOMove(posNew, 0.3f).SetEase(Ease.InOutQuad).onComplete = () =>
                {
                    PlantSelectManager.Ins.addPlant(this);
                    this.CloneOBJ();
                    this.transform.SetParent(PlantSelectManager.Ins.transform, false);
                    PlantList.Ins.removePlant(this);
                };

                Debug.Log("Add Plant");
                return;
            }
            else if (PlantSelectManager.Ins.HavePlant(this))
            {
                HorizontalLayoutGroup hl = PlantSelectManager.Ins.GetComponent<HorizontalLayoutGroup>();
                GridLayoutGroup gr = PlantList.Ins.GetComponent<GridLayoutGroup>();
                //tat layout de ko bi dich chuyen
                gr.enabled = false;
                hl.enabled = false;
                //lay pos mơi
                Vector3 posNew = PlantList.Ins.GetNextSlotWorldPos(this);
                //setparent ve plantlist
                this.transform.SetParent(PlantList.Ins.transform, true);

                //di chuyen den pos moi
                transform.DOMove(posNew, 0.3f).SetEase(Ease.InOutQuad).onComplete = () =>
                {

                    //batlai layout
                    gr.enabled = true;
                    hl.enabled = true;

                    PlantList.Ins.addPlant(this);
                    //lay index cua clone
                    int index = this.GetIndex();
                    DestroyImmediate(this.clone);

                    this.transform.SetSiblingIndex(index);
                    PlantSelectManager.Ins.removePlant(this);
                };
                Debug.Log("Remove Plant");
                return;
            }

        }
        else if (GameState.Ins.gamestate == GameStateType.Play)
        {
            if (ObjClick.Ins.haveclick && ClickManager.Ins.type == this.type)
            {
                ClickManager.Ins.Clear();
                return;
            }
            if (InGameManager.Ins.Sun >= price && time >= cooldown)
            {
                Debug.Log("ClickBuy");
                ClickManager.Ins.Clear();

                ObjClick.Ins.haveclick = true;
                ObjClick.Ins.sr.sprite = icon.sprite;

                ClickManager.Ins.plantSlot = this;
                ClickManager.Ins.price = price;
                ClickManager.Ins.Onbuy = true;

                ClickManager.Ins.type = this.type;
            }
            else
            {
                Debug.Log("Can't Buy");
            }
        }
    }
    public PlType GetPlantType()
    {
        return type;
    }
    private void SetSprite(PlType type)
    {
        switch (type)
        {
            case PlType.sunflower:
                icon.sprite = spriteList.sprites[0];
                break;
            case PlType.peashooter:
                icon.sprite = spriteList.sprites[1];
                break;
            case PlType.wallnut:
                icon.sprite = spriteList.sprites[2];
                break;
            default:
                break;
        }
    }
    public void CloneOBJ()
    {
        clone = new GameObject("clone");
        RectTransform tempRect = clone.AddComponent<RectTransform>();
        int index = this.transform.GetSiblingIndex();
        clone.transform.SetParent(this.transform.parent);
        clone.transform.SetSiblingIndex(index);

    }

    public int GetIndex()
    {
        return clone.transform.GetSiblingIndex();
    }

}

public enum PlType
{
    slove = -2,
    None = -1,
    sunflower = 0,
    peashooter = 1,
    wallnut = 2,
    tallnut = 3,
    twinsunflower = 4,
    reapeater = 5

}
