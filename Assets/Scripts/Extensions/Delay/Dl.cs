using UnityEngine;
using System.Collections;
using System;

public class Dl : Singleton<Dl>
{
    public void Execute(float delay, Action actionToExecute)
    {
        StartCoroutine(DelayAction(delay, actionToExecute));
    }


    private IEnumerator DelayAction(float delay, Action actionToExecute)
    {
        yield return new WaitForSeconds(delay);
        actionToExecute?.Invoke();
    }
}