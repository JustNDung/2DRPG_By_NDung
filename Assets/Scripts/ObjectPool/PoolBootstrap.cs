using UnityEngine;
public class PoolBootstrap : MonoBehaviour
{
    [Header("ThunderStrike")]
    [SerializeField] private GameObject thunderStrike;
    [SerializeField] private string thunderStrikePoolName = "ThunderStrikePool";
    [SerializeField] private int thunderStrikePoolSize = 5;

    [Header("ThunderSplash")]
    [SerializeField] private GameObject thunderSplash;
    [SerializeField] private string thunderSplashPoolName = "ThunderSplashPool";
    [SerializeField] private int thunderSplashPoolSize = 10;
    [Header("Bolt")]
    [SerializeField] private GameObject bolt;
    [SerializeField] private string boltPoolName = "BoltPool";
    [SerializeField] private int boltPoolSize = 15;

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

    [Header("PlayerClone")]
    [SerializeField] private GameObject playerClone;
    [SerializeField] private string playerClonePoolName = "PlayerClonePool";
    [SerializeField] private int playerClonePoolSize = 5;

    [Header("PlayerAfterImage")]
    [SerializeField] private GameObject playerAfterImage;
    [SerializeField] private string playerAfterImagePoolName = "PlayerAfterImagePool";
    [SerializeField] private int playerAfterImagePoolSize = 5;

    void Start()
    {
        PoolManager.Instance.CreatePool(thunderStrikePoolName, thunderStrike, thunderStrikePoolSize);
        PoolManager.Instance.CreatePool(thunderSplashPoolName, thunderSplash, thunderSplashPoolSize);
        PoolManager.Instance.CreatePool(boltPoolName, bolt, boltPoolSize);
        PoolManager.Instance.CreatePool(fireballPoolName, fireball, fireballPoolSize);
        PoolManager.Instance.CreatePool(arrowPoolName, arrow, arrowPoolSize);

        PoolManager.Instance.CreatePool(hitFX00PoolName, hitFX00, hitFX00PoolSize);
        PoolManager.Instance.CreatePool(hitFXCriticalPoolName, hitFXCritical, hitFXCriticalPoolSize);
        PoolManager.Instance.CreatePool(popUpTextPoolName, popUpText, popUpTextPoolSize);

        PoolManager.Instance.CreatePool(explosion1PoolName, explosion1, explosion1PoolSize);

        PoolManager.Instance.CreatePool(playerClonePoolName, playerClone, playerClonePoolSize);
        PoolManager.Instance.CreatePool(playerAfterImagePoolName, playerAfterImage, playerAfterImagePoolSize);

    }
}
