using UnityEngine;
public class PoolBootstrap : MonoBehaviour
{
    [Header("Fireball")]
    [SerializeField] private GameObject fireball;
    [SerializeField] private string fireballPoolName = "FireballPool";
    [SerializeField] private int fireballPoolSize = 5;
    [Header("Arrow")]
    [SerializeField] private GameObject arrow;
    [SerializeField] private string arrowPoolName = "ArrowPool";
    [SerializeField] private int arrowPoolSize = 5;

    void Start()
    {
        PoolManager.Instance.CreatePool(fireballPoolName, fireball, fireballPoolSize);
        PoolManager.Instance.CreatePool(arrowPoolName, arrow, arrowPoolSize);
    }
}
