using UnityEngine;
public class PoolBootstrap : MonoBehaviour
{
    [Header("Fireball")]
    [SerializeField] private GameObject fireball;
    [SerializeField] private string fireballPoolName = "FireballPool";
    [SerializeField] private int fireballPoolSize = 10;

    void Start()
    {
        PoolManager.Instance.CreatePool(fireballPoolName, fireball, fireballPoolSize);
    }
}
