using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class Plants : MonoBehaviour
{
    [field: SerializeField] protected int type;
    [field: SerializeField] protected float hp;
    [field: SerializeField] protected float hpmax;
    [field: SerializeField] protected float dame;
    [field: SerializeField] protected float attackSpeed;
    [field: SerializeField] protected float attackRange;
    [field: SerializeField] protected Vector3 range;
    [field: SerializeField] protected LayerMask zomLM;
    [field: SerializeField] public PlType plType;
    [field: SerializeField] Image imghp;
    [field: SerializeField] TextMeshProUGUI texthp;
   
    private float timedelay;

    public virtual void OnInit(int type,float hp, float dame, float attackSpeed, float attackRange)
    {   this.type = type; 
        this.hp = hp;
        this.hpmax = hp;
        imghp.fillAmount = 1;
        texthp.text = hp + "/" + hpmax;
        this.dame = dame; 
        this.attackSpeed = attackSpeed; 
        this.attackRange = attackRange*7;
        range = new Vector3(this.attackRange, 0, 0);
    }
   
    public virtual void Injured(float hp)
    {
        this.hp -= hp;
        imghp.fillAmount = this.hp /hpmax;
        texthp.text = this.hp + "/" + hpmax;
    }

    public virtual void Die()
    {
        transform.parent.GetComponent<Tile>().haveplant = false;
        Destroy(gameObject);
    }

    public virtual void Attack()
    {
    }

    public virtual bool InRange()
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position+ Vector3.right * 0.1f,  transform.position + range, zomLM);
        Debug.DrawLine(transform.position, transform.position + range, Color.red);
        if (hit.collider)
        {
       //     Debug.Log("co the bawn");
            return true;
        }
        return false;
    }
    
    protected virtual void Update()
    {   
        if (this.hp <= 0)
        {
            Die();
        }
        timedelay += Time.deltaTime;
        if (timedelay > attackSpeed )
        {   if (type == 0 || InRange())
            {
                timedelay = 0;
                Attack();
            }
        }
    }
}