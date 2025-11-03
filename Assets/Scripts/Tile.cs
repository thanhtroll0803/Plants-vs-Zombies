using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public bool haveplant;
    public SpriteRenderer sr; // cache


    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.size = new Vector2(7, 7);
    }
    void OnEnable()
    {
        haveplant = false;
    }
}
