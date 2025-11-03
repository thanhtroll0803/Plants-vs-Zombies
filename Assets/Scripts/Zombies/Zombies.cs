using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public abstract class Zombies : MonoBehaviour
{
    [field: SerializeField] protected float speed { get; set; }
    [field: SerializeField] protected float hp;
    [field: SerializeField] protected float hpmax;
    [field: SerializeField] protected float slowTime;
    [field: SerializeField] protected float dame;
    [field: SerializeField] protected float attackSpeed;
    [field: SerializeField] protected float attackRange;
    [field: SerializeField] protected Vector3 range;
    [field: SerializeField] protected ZombieType type;
    [field: SerializeField] protected LayerMask planLM;
    [field: SerializeField] protected SpriteRenderer srr;
    [field: SerializeField] Image imghp;
    [field: SerializeField] TextMeshProUGUI texthp;
    [field: SerializeField] private Animator anim;
    [field: SerializeField] public ZombieState state { get; set; }
    private Color normalColor = Color.white;
    private Color iceColor = Color.cyan;
    private string currentAnim;
    private float timedelay;

    public virtual void OnInit(ZombieType type, float hp, float dame, float attackSpeed, float attackRange, float speed)
    {
        this.type = type;
        this.state = ZombieState.Walking;
        this.hp = hp;
        this.hpmax = hp;
        this.dame = dame;
        this.attackSpeed = attackSpeed;
        this.attackRange = attackRange * 7;
        this.speed = speed;
        imghp.fillAmount = 1;
        texthp.text = hp + "/" + hpmax;
        range = new Vector3(this.attackRange, 0, 0);
    }

    public virtual void Injured(float hp)
    {
        this.hp -= hp;
        imghp.fillAmount = this.hp / hpmax;
        texthp.text = this.hp + "/" + hpmax;
    }
    public virtual void Ice(float time)
    {
        this.slowTime = time;
    }
    public virtual void DieA()
    {
        state = ZombieState.Dead;
        GameState.Ins.zombiekilled += 1;
        ChangeAnim("Die");


    }
    public virtual void DieB()
    {
        Dl.Ins.Execute(0.2f, () =>
      {
          Debug.Log("Destroy");
          Destroy(gameObject);
      });
    }

    public virtual void Attack()
    {

    }

    public virtual bool InRange()
    {
        RaycastHit2D hit = Physics2D.Linecast(transform.position, transform.position - range, planLM);
        Debug.DrawLine(transform.position, transform.position - range, Color.red);
        if (hit.collider)
        {
            return true;
        }
        return false;
    }

    private void FixedUpdate()
    {
        if (!InRange() && state != ZombieState.Dead)
        {
            if (slowTime > 0)
            {
                gameObject.transform.position -= new Vector3((speed / 2) * Time.fixedDeltaTime, 0, 0);
            }
            else
            { gameObject.transform.position -= new Vector3(speed * Time.fixedDeltaTime, 0, 0); }
            ChangeAnim("Walk");
        }
    }

    protected virtual void Update()
    {
        if (slowTime > 0)
        {
            srr.color = iceColor;
            slowTime -= Time.deltaTime;

        }
        else
        {
            srr.color = normalColor;
        }
        if (state != ZombieState.Dead)
        {
            if (this.hp <= 0)
            {
                DieA();
            }
            timedelay += Time.deltaTime;
            if (timedelay > attackSpeed && InRange())
            {
                timedelay = 0;
                ChangeAnim("Attack");
                // Attack();
            }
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
public enum ZombieState
{
    Walking = 0,
    Dead = 1,
    Jump = 2,

}
public enum ZombieType
{
    Normal = 0,
    Conehead = 1,
    Buckethead = 2,
    Polevaulting = 3,
    ScreenDoor = 4,
    Football = 5
}