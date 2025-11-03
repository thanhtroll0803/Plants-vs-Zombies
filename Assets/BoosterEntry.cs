using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public abstract class BoosterEntry : MonoBehaviour
{
    [field: SerializeField] private float cooldown;
    [field: SerializeField] private float time;
    [field: SerializeField] private Image icon;

    private void OnEnable()
    {
        time = 0f;
    }
    private void Update()
    {
        if (time < cooldown)
        {
            time += Time.deltaTime;
            icon.fillAmount = time / cooldown;
        }
        else icon.fillAmount = 1;

    }
    public virtual void Use()
    {
        if (time < cooldown) return;
        time = 0;
    }
}


