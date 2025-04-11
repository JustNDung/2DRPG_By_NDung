using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    private Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        
    }

    public void CreatePool(string key, GameObject prefab, int size)
    {
        if (!objectPools.ContainsKey(key))
        {
           GameObject poolParent = new GameObject($"Pool_{key}");
           poolParent.transform.SetParent(this.transform); // giữ nó dưới PoolManager

           // Tạo ObjectPool và truyền parent vào
           objectPools[key] = new ObjectPool(prefab, size, poolParent.transform);
        }
    }

    public GameObject Get(string key)
    {
        if (objectPools.ContainsKey(key))
            return objectPools[key].Get();

        Debug.LogWarning($"Pool with key {key} does not exist!");
        return null;
    }

    public void Return(string key, GameObject obj, float delay)
    {
        if (objectPools.ContainsKey(key))
            objectPools[key].Return(obj, delay);
    }
}
