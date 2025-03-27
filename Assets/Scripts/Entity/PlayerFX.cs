using UnityEngine;
using Cinemachine;

public class PlayerFX : EntityFX
{
    [Header("Screen shake FX")]
    private CinemachineImpulseSource screenShake;  
    [SerializeField] private float shakeMultiplier;
    public Vector3 shakeSwordImpact;
    public Vector3 shakeHighDamage;  

    [Header("After image fx")]
    [SerializeField] private GameObject afterImagePrefab;
    private Transform afterImageParent;
    [SerializeField] private int afterImagePoolSize = 5;
    private GameObjectPooling afterImagePool;
    [SerializeField] private float colorLooseRate;
    [SerializeField] private float afterImageCooldown;
    private float afterImageCooldownTimer;

    [Space]
    [SerializeField] private ParticleSystem dustFX; 

    protected override void Start()
    {
        base.Start();

        afterImageParent = new GameObject(name + "AfterImageHolder").transform;
        afterImagePool = new GameObjectPooling(afterImagePrefab, afterImagePoolSize, afterImageParent);
        
        screenShake = GetComponent<CinemachineImpulseSource>();
    }

    private void Update()
    {
        afterImageCooldownTimer -= Time.deltaTime;
    }

    public void ScreenShake(Vector3 shakePower) {
        screenShake.m_DefaultVelocity = new Vector3(shakePower.x * player.facingDirection, shakePower.y) * shakeMultiplier;
        screenShake.GenerateImpulse();
    }

    public void CreateAfterImage() {
        if (afterImageCooldownTimer < 0)
        {
            afterImageCooldownTimer = afterImageCooldown;
            
            GameObject afterImage = afterImagePool.Get(); 
            afterImage.transform.position = transform.position;
            afterImage.transform.rotation = transform.rotation;
            
            if (afterImage.TryGetComponent(out AfterImageFX afterImageFX)) {
                afterImageFX.SetUpAfterImage(spriteRenderer.sprite, colorLooseRate, afterImagePool);
            }
        }
    }

    public void PlayDustFX() {
        if (dustFX != null) {
            dustFX.Play();
        }
    }
}
