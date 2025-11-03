using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TallNut : Plants
{
    [field: SerializeField] private Sprite[] sr;
    [field: SerializeField] private SpriteRenderer _sr;
    // Start is called before the first frame update
    void Start()
    {
        OnInit(0, 500, 0, 999, 0);
    }

    // Update is called once per frame
    new void Update()
    {
        if (hp > 360)
        {
            _sr.sprite = sr[0];
        }
        base.Update();
        if (hp <= 360 && hp > 180)
        {
            _sr.sprite = sr[1];

        }
        if (hp <= 180)
        {
            _sr.sprite = sr[2];

        }
    }
}
