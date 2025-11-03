using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieLine : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] Transform B;
    [SerializeField] LayerMask zomLM;

    // Update is called once per frame
    void Update()
    {
        if (InRange())
        {
            Debug.Log("die");
            GameState.Ins.gamestate = GameStateType.GameOver;
        }
    }
    public bool InRange()
    {
        RaycastHit2D hit = Physics2D.Linecast(A.position, B.position, zomLM);
        Debug.DrawLine(A.position, B.position, Color.blue);
        if (hit.collider)
        {
            //     Debug.Log("co the bawn");
            return true;
        }
        return false;
    }
}
