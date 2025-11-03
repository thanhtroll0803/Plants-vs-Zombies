using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Reapeater : Plants
{
    [field: SerializeField] private GameObject peaPrefab;
    private Pea currentpea;

    void Start()
    {
        OnInit(1, 100, 10, 1.5f, 7);

    }
    public override void Attack()
    {

        base.Attack();
        for (int i = 0; i < 2; i++)
        {
            Vector3 pospea = transform.position + new Vector3(3f + i*2f, 1.5f, 0);
            currentpea = PoolEX.Spawn<Pea>(peaPrefab, pospea, Quaternion.identity);
            //currentpea.transform.SetParent(transform);
            currentpea.OnInit(15, 1);
        }
    }


}
