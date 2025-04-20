using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StateObjectInfo
{
    public string id;
    public string name;
    public GameObject obj;
    public float duration;
    public float cooldown;
    [System.NonSerialized] public bool isOnCooldown = false;
}

public class StateInfo : MonoBehaviour
{
    public ArenaState state;
    public GameObject stateObject;
    public float duration;
    public List<StateObjectInfo> stateObjects;
    [SerializeField] protected CharacterStats stats;

    // Kích hoạt object cụ thể theo ID
    public void ActivateObject(string id)
    {
        var objInfo = stateObjects.Find(o => o.id == id);
        if (objInfo != null && objInfo.obj != null && !objInfo.isOnCooldown)
        {
            StartCoroutine(HandleActivation(objInfo));
        }
    }

    private IEnumerator HandleActivation(StateObjectInfo objInfo)
    {
        while (true)
        {
            // Bật object
            if (objInfo.obj != null)
                objInfo.obj.SetActive(true);

            // Đợi duration để tắt
            if (objInfo.duration > 0)
            {
                yield return new WaitForSeconds(objInfo.duration);
                if (objInfo.obj != null)
                    objInfo.obj.SetActive(false);
            }

            // Nếu có cooldown thì đợi
            if (objInfo.cooldown > 0)
            {
                objInfo.isOnCooldown = true;
                yield return new WaitForSeconds(objInfo.cooldown);
                objInfo.isOnCooldown = false;
            }
            else
            {
                break; // Không cooldown → chỉ chạy 1 lần
            }
        }
    }

    public void DeactivateObject(string id)
    {
        var objInfo = stateObjects.Find(o => o.id == id);
        if (objInfo != null && objInfo.obj != null)
        {
            objInfo.obj.SetActive(false);
        }
    }

    public void ActivateAll()
    {
        foreach (var objInfo in stateObjects)
        {
            if (objInfo.obj != null && !objInfo.isOnCooldown)
            {
                StartCoroutine(HandleActivation(objInfo));
            }
        }
    }

    public void DeactivateAll()
    {
        foreach (var objInfo in stateObjects)
        {
            if (objInfo.obj != null)
                objInfo.obj.SetActive(false);
        }
    }
}
