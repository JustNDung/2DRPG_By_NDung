using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ObjectPool
{    
    private Queue<GameObject> pool = new Queue<GameObject>();
    // A projectile may hit early and be borrowed again before its lifetime expires.
    private readonly Dictionary<GameObject, int> deadlines = new Dictionary<GameObject, int>();
    private int generation;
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
        GameObject obj = Take();

        // Kiểm soát thời gian tồn tại
        float timeToLive = lifeTime ?? defaultLifeTime;
        if (timeToLive > 0)
        {
            Return(obj, timeToLive);
        }

        return obj;
    }

    private GameObject Take()
    {
        while (pool.Count > 0 && !pool.Peek()) pool.Dequeue();
        if (pool.Count == 0) CreateNewObject();
        var obj = pool.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public GameObject Get() {
        GameObject obj = Take();
        return obj;
    }

    public void Return(GameObject obj, float delay)
    {
        if (!obj) return;
        if (delay <= 0) { deadlines.Remove(obj); Recycle(obj); return; }
        deadlines[obj] = ++generation;
        CoroutineHelper.Instance.StartCoroutine(ReturnAfter(obj, delay, generation));
    }

    private IEnumerator ReturnAfter(GameObject obj, float delay, int token)
    {
        yield return new WaitForSeconds(delay);
        if (!deadlines.TryGetValue(obj, out int current) || current != token) yield break;
        deadlines.Remove(obj);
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
