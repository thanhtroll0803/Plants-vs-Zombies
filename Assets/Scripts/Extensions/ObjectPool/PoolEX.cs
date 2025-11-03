using UnityEngine;

public static class PoolEX
{

    public static T Spawn<T>(this GameObject prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        return ObjectPoolManager.Ins.Spawn<T>(prefab, position, rotation);
    }


    public static GameObject Spawn(this GameObject prefab, Vector3 position, Quaternion rotation)
    {
        return ObjectPoolManager.Ins.Spawn(prefab, position, rotation);
    }


    public static void Release(this GameObject instance)
    {
        ObjectPoolManager.Ins.Release(instance);
    }
}