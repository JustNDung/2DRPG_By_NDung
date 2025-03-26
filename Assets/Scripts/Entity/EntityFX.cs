using System.Collections;
using UnityEngine;
using Cinemachine;

public class EntityFX : MonoBehaviour
{
    private Player player;
    private SpriteRenderer spriteRenderer;

    [Header("Pop up text FX")]
    [SerializeField] private GameObject popUpTextPrefab;
    [SerializeField] private int popUpTextPoolSize = 6;
    private GameObjectPooling popUpTextPool;

    [Header("Screen shake FX")]
    private CinemachineImpulseSource screenShake;  
    [SerializeField] private float shakeMultiplier;
    public Vector3 shakeSwordImpact;
    public Vector3 shakeHighDamage;    
    [Header("After image fx")]
    [SerializeField] private GameObject afterImagePrefab;
    [SerializeField] private int afterImagePoolSize = 5;
    private GameObjectPooling afterImagePool;
    [SerializeField] private float colorLooseRate;
    [SerializeField] private float afterImageCooldown;
    private float afterImageCooldownTimer;

    [Header("Flash FX")] 
    [SerializeField] private float flashDuration;
    [SerializeField] private Material hitMaterial;
    private Material defaultMaterial;

    [Header("Ailment colors")] 
    [SerializeField] private Color[] chillColors;
    [SerializeField] private Color[] igniteColors;
    [SerializeField] private Color[] shockColors;
    [SerializeField] private float igniteRepeatRate = 0.3f;

    [Header("Ailment particles")]
    [SerializeField] private ParticleSystem igniteFX;
    [SerializeField] private ParticleSystem chillFX;
    [SerializeField] private ParticleSystem shockFX;

    [Header("Hit FX")]
    [SerializeField] private GameObject hitFXPrefab;
    [SerializeField] private int hitFXPoolSize = 5;
    private GameObjectPooling hitFX00Pool;

    [Space]
    [SerializeField] private GameObject hitFXCriticalPrefab;
    [SerializeField] private int hitFXCriticalPoolSize = 2;
    private GameObjectPooling hitFXCriticalPool;
    [Space]
    [SerializeField] private ParticleSystem dustFX; 

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
        screenShake = GetComponent<CinemachineImpulseSource>();
        defaultMaterial = spriteRenderer.material;   
        player = PlayerManager.instance.player;

        hitFX00Pool = new GameObjectPooling(hitFXPrefab, hitFXPoolSize);
        hitFXCriticalPool = new GameObjectPooling(hitFXCriticalPrefab, hitFXCriticalPoolSize);
        afterImagePool = new GameObjectPooling(afterImagePrefab, afterImagePoolSize);
        popUpTextPool = new GameObjectPooling(popUpTextPrefab, popUpTextPoolSize);
    }

    private void Update()
    {
        afterImageCooldownTimer -= Time.deltaTime;
    }

    public void CreatePopUpText(string text) {
        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(3f, 5f);
        Vector3 positionOffset = new Vector3(randomX, randomY, 0);

        GameObject popUpText = popUpTextPool.Get();
        
        if (popUpText.TryGetComponent(out PopUpTextFX popUpTextFX)) {
            popUpTextFX.SetupText(text, popUpTextPool, transform.position + positionOffset);
        }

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
    public void MakeTransparent(bool transparent)
    {
        if (transparent)
        {
            spriteRenderer.color = Color.clear;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    private IEnumerator FlashFX()
    {
        spriteRenderer.material = hitMaterial;
        Color currentColor = spriteRenderer.color;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = currentColor;
        spriteRenderer.material = defaultMaterial;
    }

    private void RedColorBlink() {
        if (spriteRenderer.color != Color.white) {
            spriteRenderer.color = Color.white;
        } else {
            spriteRenderer.color = Color.red;
        }
    }

    private void CancelColorChange() {
        CancelInvoke();
        spriteRenderer.color = Color.white;
        
        igniteFX.Stop();
        chillFX.Stop();
        shockFX.Stop();
    }

    public void IgniteFxFor(float seconds)
    {
        igniteFX.Play();
        InvokeRepeating("IgniteColorFx", 0, igniteRepeatRate);
        Invoke("CancelColorChange", seconds);
    }
    
    public void ChillFxFor(float seconds)
    {
        chillFX.Play();
        InvokeRepeating("ChillColorFx", 0, igniteRepeatRate);
        Invoke("CancelColorChange", seconds);
    }
    
    public void ShockFxFor(float seconds)
    {
        shockFX.Play();
        InvokeRepeating("ShockColorFx", 0, igniteRepeatRate);
        Invoke("CancelColorChange", seconds);
    }

    private void IgniteColorFx()
    {
        if (spriteRenderer.color != igniteColors[0])
        {
            spriteRenderer.color = igniteColors[0];
        }
        else
        {
            spriteRenderer.color = igniteColors[1];
        }
    }
    
    private void ChillColorFx()
    {
        if (spriteRenderer.color != chillColors[0])
        {
            spriteRenderer.color = chillColors[0];
        }
        else
        {
            spriteRenderer.color = chillColors[1];
        }
    }

    private void ShockColorFx()
    {
        if (spriteRenderer.color != shockColors[0])
        {
            spriteRenderer.color = shockColors[0];
        }
        else
        {
            spriteRenderer.color = shockColors[1];
        }
    }

    public void CreateHitFX(Transform target, bool critical)
    {
        float randomZRotation = Random.Range(-90, 90);
        float xPosition = Random.Range(-0.5f, 0.5f);
        float yPosition = Random.Range(-0.5f, 0.5f);
        GameObject hitPrefab = null;

        if (!critical)
        {
            hitPrefab = hitFX00Pool.GetAndReturnAfter(.5f);
            hitPrefab.transform.rotation = Quaternion.Euler(0, 0, randomZRotation);
        }
        else
        {
            hitPrefab = hitFXCriticalPool.GetAndReturnAfter(.5f);
            hitPrefab.transform.localScale = new Vector3(GetComponent<Entity>().facingDirection, 1, 1);
            hitPrefab.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-45, 45));
        }

        hitPrefab.transform.parent = target;
        hitPrefab.transform.position = target.position + new Vector3(xPosition, yPosition, 0);
    }

    public void PlayDustFX() {
        if (dustFX != null) {
            dustFX.Play();
        }
    }
}
