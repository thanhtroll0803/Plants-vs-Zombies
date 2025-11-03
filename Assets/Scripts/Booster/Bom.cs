using UnityEngine;

public class Bom : BoosterEntry
{
    public override void Use()
    {
        base.Use();
        Zombies[] allZombies = FindObjectsOfType<Zombies>();
        foreach (Zombies zombie in allZombies)
        {
            zombie.Injured(100f);
        }
    }
}