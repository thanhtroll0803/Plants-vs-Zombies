using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjClick : Singleton<ObjClick>
{
    [field: SerializeField] private Vector3 mousePos;

    [field: SerializeField] public SpriteRenderer sr;
    [field: SerializeField] public bool haveclick;

    void Update()
    {
        if (haveclick)
        {

            sr.size = new Vector2(7, 7);
            sr.enabled = true;
            FollowMouse();
        }
        else
        {
            sr.enabled = false;
        }
    }
    private void FollowMouse()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }
}
public enum ClickType
{
    None=0,
    plant=1,
    slove=2,
    
}
