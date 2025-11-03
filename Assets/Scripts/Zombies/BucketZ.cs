using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BucketZ : Zombies
{
    [field: SerializeField] private float hatHP;
    [field: SerializeField] private bool hasHat;
    [field: SerializeField] private Sprite[] srHat;
    [field: SerializeField] private SpriteRenderer sr;
    [field: SerializeField] Image imghphat;
    [field: SerializeField] TextMeshProUGUI texthphat;
    [field: SerializeField] float hatHPMax;
    void Start()
    {
        OnInit(ZombieType.Buckethead, 100, 10, 1, 0.5f, 5f);
        hatHPMax = 200;
        hatHP = hatHPMax;
        hasHat = true;
        texthphat.text = hatHP + "";
        imghphat.fillAmount = 1;
    }

    public override void Attack()
    {
        base.Attack();
        RaycastHit2D hit = Physics2D.Linecast(transform.position, transform.position - range, planLM);
        if (hit.collider)
        { hit.collider.GetComponent<Plants>().Injured(dame); }
    }
    public override void Injured(float hp)
    {
        // base.Injured(hp);
        if (hasHat)
        {
            hatHP -= hp;
            imghphat.fillAmount = hatHP / hatHPMax;
            texthphat.text = hatHP + "";
            changehat();
        }
        else
        {
            imghphat.gameObject.SetActive(false);
            base.Injured(hp);
        }
    }
    private void changehat()
    {
        if (hatHP > 150)
        {
            sr.sprite = srHat[0];
        }
        else if (hatHP > 75)
        {
            sr.sprite = srHat[1];
        }
        else
        {
            sr.sprite = srHat[2];
        }
        if (hatHP <= 0)
        {
            hasHat = false;
            //change sprite
            sr.sprite = null;
        }
    }
}


