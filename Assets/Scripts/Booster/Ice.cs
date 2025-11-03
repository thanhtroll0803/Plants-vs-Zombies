using UnityEngine;

public class Ice : BoosterEntry
{
    public override void Use()
    {
        base.Use();

        Debug.Log("Ice zombie");
        Zombies[] allZombies = FindObjectsOfType<Zombies>();
        foreach (Zombies zombie in allZombies)
        {
            zombie.Ice(3f);
        }



    }
}