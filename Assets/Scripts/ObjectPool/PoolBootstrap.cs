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

    [Header("HitFX00")]
    [SerializeField] private GameObject hitFX00;
    [SerializeField] private string hitFX00PoolName = "HitFX00Pool";
    [SerializeField] private int hitFX00PoolSize = 10;

    [Header("HitFXCritical")]
    [SerializeField] private GameObject hitFXCritical;
    [SerializeField] private string hitFXCriticalPoolName = "HitFXCriticalPool";
    [SerializeField] private int hitFXCriticalPoolSize = 10;

    [Header("PopUpText")]
    [SerializeField] private GameObject popUpText;
    [SerializeField] private string popUpTextPoolName = "PopUpTextPool";
    [SerializeField] private int popUpTextPoolSize = 10;

    [Header("Explosion1")]
    [SerializeField] private GameObject explosion1;
    [SerializeField] private string explosion1PoolName = "Explosion1Pool";
    [SerializeField] private int explosion1PoolSize = 5;

    void Start()
    {
        PoolManager.Instance.CreatePool(fireballPoolName, fireball, fireballPoolSize);
        PoolManager.Instance.CreatePool(arrowPoolName, arrow, arrowPoolSize);

        PoolManager.Instance.CreatePool(hitFX00PoolName, hitFX00, hitFX00PoolSize);
        PoolManager.Instance.CreatePool(hitFXCriticalPoolName, hitFXCritical, hitFXCriticalPoolSize);
        PoolManager.Instance.CreatePool(popUpTextPoolName, popUpText, popUpTextPoolSize);

        PoolManager.Instance.CreatePool(explosion1PoolName, explosion1, explosion1PoolSize);

    }
}
