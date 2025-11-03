using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Pea : MonoBehaviour
{
    [field: SerializeField] private float speed;
    [field: SerializeField] private float dame;
    [field: SerializeField] private UnityEngine.Vector3 range;
    [field: SerializeField] protected LayerMask zomLM;
    [field: SerializeField] private float timeDes, time;
    [field: SerializeField] private Animator anim;
    private string currentAnim;
    public void OnInit(float dame, float speed)
    {
        timeDes = 10f;
        time = 0;
        this.speed = speed;
        this.dame = dame;
        range = new Vector3(this.speed, 0, 0);

    }


    private void FixedUpdate()
    {
        time += Time.fixedDeltaTime;
        if (time > timeDes)
        {
            PoolEX.Release(gameObject);
        }
        gameObject.transform.position += new Vector3(this.speed, 0, 0);
        RaycastHit2D hit = Physics2D.Linecast(transform.position, transform.position + range, zomLM);
        Debug.DrawLine(transform.position, transform.position + range, Color.red);
        if (hit.collider)
        {
            hit.collider.GetComponent<Zombies>().Injured(dame);
            PoolEX.Release(gameObject);
        }
    }

    private void ChangeAnim(string animName)
    {
        if (currentAnim == animName) return;

        anim.ResetTrigger(currentAnim);
        currentAnim = animName;
        anim.SetTrigger(animName);

    }


}
