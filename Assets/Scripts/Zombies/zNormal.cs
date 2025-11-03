using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class zNormal : Zombies
{
 
    void Start()
    {
        OnInit(ZombieType.Normal,100, 10, 1, 0.5f,5f);
    }

    public override void Attack()
    {
        base.Attack();
        RaycastHit2D hit = Physics2D.Linecast(transform.position, transform.position - range, planLM);
        if (hit.collider)
        { hit.collider.GetComponent<Plants>().Injured(dame); }
    }
}


