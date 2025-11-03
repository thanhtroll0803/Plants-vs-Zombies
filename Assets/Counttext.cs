using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Counttext : MonoBehaviour
{
    [field: SerializeField] private TextMeshProUGUI textcount;

    private float time;

    void OnEnable()
    {
        time = 4f;
    }

    // Update is called once per frame
    void Update()
    {
        Coutndown();
    }
    private void Coutndown()
    {
        time -= Time.deltaTime;
        if (time > 1)
        {
            textcount.text = ((int)time).ToString();
        }
        else
        {

            textcount.text = "Go!";

        }
        if (time < 0)
        {
            textcount.text = "";

            GameState.Ins.gamestate = GameStateType.Play;
            gameObject.SetActive(false);
        }
    }
}
