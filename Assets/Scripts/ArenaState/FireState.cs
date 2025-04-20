using UnityEngine;

public class FireState : StateInfo
{
    [Header("ThunderSplashAttack")]
    [SerializeField] private Vector2 intialThunderSplashPosition;
    [SerializeField] private Vector2 thunderSplashOffset;
    [SerializeField] private float thunderSplashCooldown;
    private float thunderSplashCooldownTimer;
    
    private void OnEnable()
    {
        ActivateAll();
    }

    private void OnDisable()
    {
        DeactivateAll();
    }

    private void Start()
    {
        thunderSplashCooldownTimer = thunderSplashCooldown;
    }

    private void Update()
    {
        thunderSplashCooldownTimer -= Time.deltaTime;
        if (thunderSplashCooldownTimer <= 0)
        {
            ThunderSplashAttack();
            thunderSplashCooldownTimer = thunderSplashCooldown;
        }
    }

    private void ThunderSplashAttack() {
        for (int i = 0; i < 3; i++) {
            GameObject thunderSplash = PoolManager.Instance.Get("ThunderSplashPool");
            if (thunderSplash != null) {
                thunderSplash.GetComponent<ThunderSplash>().SetupThunderSplash(intialThunderSplashPosition + thunderSplashOffset * i, stats);
            }
        }
    }
}
