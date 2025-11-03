using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.PlayerLoop.PreUpdate;

public class Sun : MonoBehaviour
{

    [field: SerializeField] private int price;
    [field: SerializeField] private Transform posmove;
    [field: SerializeField] private float timeDes, time;
    [field: SerializeField] private SpriteRenderer sr;
    [field: SerializeField] private bool nearDes;
    [field: SerializeField] private bool canUpdate;

    public void OnInit(int price)
    {
        canUpdate = true;
        nearDes = false;
        sr = this.GetComponent<SpriteRenderer>();
        this.price = price;
        time = 0;
        timeDes = 5f;
    }
    public int GetPrice()
    {


        return price;

    }
    public void MoveAndDestroy()
    {
        canUpdate = false;
        DOTween.Kill(transform);
         DOTween.Kill(sr);
        transform.DOMove(posmove.position, 0.6f)
           .SetEase(Ease.OutQuad)
           .OnComplete(() => PoolEX.Release(gameObject));
    }
    private void Update()
    {
        if (canUpdate)
        {
            time += Time.deltaTime;
            if (time > timeDes - 2 && !nearDes)
            {
                nearDes = true;
                sr.DOFade(0f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).OnKill(() => sr.color = new Color(1, 1, 1, 1f));
            }
            if (time > timeDes)
            {
                DOTween.Kill(transform);
                DOTween.Kill(sr);
                PoolEX.Release(gameObject);
            }
        }

    }
}
