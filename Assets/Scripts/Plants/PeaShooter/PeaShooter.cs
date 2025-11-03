using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PeaShooter : Plants
{
    [field: SerializeField] private GameObject peaPrefab;
    private Pea currentpea;
    [field: SerializeField] private Animator anim;
    private string currentAnim;

    void Start()
    {
        OnInit(1, 60, 10, 1.5f, 7);
       // ChangeAnim("Idle");

    }
    public override void Attack()
    {

        base.Attack();
        ChangeAnim("Attack");

    }
    public void Fire()
    {
        currentpea = PoolEX.Spawn<Pea>(peaPrefab, transform.position + new Vector3(3f, 1.5f, 0), Quaternion.identity);
        //currentpea.transform.SetParent(transform);
        currentpea.OnInit(15, 1);
    }
    public void Idle()
    {
        ChangeAnim("Idle");
    }
    private void ChangeAnim(string animName)
    {
        if (currentAnim == animName) return;

        anim.ResetTrigger(currentAnim);
        currentAnim = animName;
        anim.SetTrigger(animName);

    }
    

}
