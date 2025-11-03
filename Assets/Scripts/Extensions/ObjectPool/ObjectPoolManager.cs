using UnityEngine;
using System.Collections.Generic;

public class ObjectPoolManager : Singleton<ObjectPoolManager>
{
    private Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();


    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new Queue<GameObject>();
        }

        GameObject objToSpawn;

        if (pools[prefab].Count > 0)
        {
            objToSpawn = pools[prefab].Dequeue();
            objToSpawn.transform.SetPositionAndRotation(position, rotation);
            objToSpawn.SetActive(true);
        }
        else
        {
            objToSpawn = Instantiate(prefab, position, rotation);
            //set parent cho gon
            objToSpawn.transform.SetParent(this.transform);
            objToSpawn.AddComponent<PooledObject>().originalPrefab = prefab;
        }

        return objToSpawn;
    }


    public T Spawn<T>(GameObject prefab, Vector3 position, Quaternion rotation) where T : Component
    {

        GameObject objInstance = Spawn(prefab, position, rotation);


        T component = objInstance.GetComponent<T>();
        

        return component;
    }


    public void Release(GameObject instance)
    {
        PooledObject pooledObject = instance.GetComponent<PooledObject>();
        if (pooledObject == null)
        {
            Debug.LogWarning(" Release obj khong trong pool!");
            Destroy(instance);
            return;
        }
        instance.SetActive(false);
        pools[pooledObject.originalPrefab].Enqueue(instance);
    }
}