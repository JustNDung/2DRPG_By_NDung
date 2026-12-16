using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ObjectPool
{    
    private Queue<GameObject> pool = new Queue<GameObject>();
    private GameObject prefab;
    private Transform parent;
    
    private float defaultLifeTime = 10f;

    public ObjectPool(GameObject prefab, int initialSize, Transform parent = null, float defaultLifeTime = 10f)
    {
        this.prefab = prefab;
        this.parent = parent;
        this.defaultLifeTime = defaultLifeTime;

        for (int i = 0; i < initialSize; i++)
        {
            CreateNewObject();
        }
    }

    private GameObject CreateNewObject()
    {
        GameObject obj = Object.Instantiate(prefab, parent);
        obj.SetActive(false);
        pool.Enqueue(obj);
        return obj;
    }

    public GameObject GetAndReturnAfter(float? lifeTime = null)
    {
        if (pool.Count == 0)
        {
            CreateNewObject();
        }

        GameObject obj = pool.Dequeue();
        if (obj == null)
        {
            obj = CreateNewObject();
        }
        
        obj.SetActive(true);

        // Kiểm soát thời gian tồn tại
        float timeToLive = lifeTime ?? defaultLifeTime;
        if (timeToLive > 0)
        {
            Return(obj, timeToLive);
        }

        return obj;
    }

    public GameObject Get() {
        if (pool.Count == 0)
        {
            CreateNewObject();
        }

        GameObject obj = pool.Dequeue();
        if (obj == null)
        {
            obj = CreateNewObject();
        }
        
        obj.SetActive(true);
        return obj;
    }

    public void Return(GameObject obj, float delay)
    {
        if (delay <= 0) { Recycle(obj); return; }
        CoroutineHelper.Instance.StartCoroutine(ReturnAfter(obj, delay));
    }

    private IEnumerator ReturnAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Recycle(obj);
    }

    private void Recycle(GameObject obj)
    {
        if (obj && obj.activeSelf)
        {
            obj.transform.SetParent(parent);  
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }
}

public class CoroutineHelper : MonoBehaviour
{
    private static CoroutineHelper _instance;
    public static CoroutineHelper Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new GameObject("CoroutineHelper");
                _instance = obj.AddComponent<CoroutineHelper>();
                DontDestroyOnLoad(obj);
            }
            return _instance;
        }
    }
}
