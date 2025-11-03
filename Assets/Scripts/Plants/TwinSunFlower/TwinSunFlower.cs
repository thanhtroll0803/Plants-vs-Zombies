using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TwinSunFlower : Plants
{
    [field: SerializeField] private GameObject sunprefab;
    void Start()
    {
        OnInit(0, 100, 0, 10, 0);

    }
    public override void Attack()
    {

        base.Attack();
        for (int i = 0; i < 2; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-4, 4), Random.Range(-4, 4), 0);
            Sun sun = PoolEX.Spawn<Sun>(sunprefab, transform.position, Quaternion.identity);
            sun.transform.DOJump(transform.position + pos, 1.5f, 1, 1f)
               .SetEase(Ease.OutQuad)
               ;

            sun.OnInit(50);
        }
    }
}
