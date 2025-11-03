using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SunFlower : Plants
{
    [field: SerializeField] private GameObject sunprefab;
    void Start()
    {
        OnInit(0, 60, 0, 10, 0);

    }
    public override void Attack()
    {

        base.Attack();
        Vector3 pos = new Vector3(Random.Range(-4, 4), Random.Range(-4, 4), 0);
        Sun sun = PoolEX.Spawn<Sun>(sunprefab, transform.position, Quaternion.identity);
        sun.transform.DOJump(transform.position + pos, 1.5f, 1, 1f)
           .SetEase(Ease.OutQuad)
           ;
        // sun.transform.SetParent(transform);
        sun.OnInit(50);
    }
}
