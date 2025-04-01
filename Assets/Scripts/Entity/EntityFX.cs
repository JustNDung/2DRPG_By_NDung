using System.Collections;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    protected Player player;
    protected SpriteRenderer spriteRenderer;

    [Header("Pop up text FX")]
    [SerializeField] private GameObject popUpTextPrefab;
    private Transform popUpTextParent;
    [SerializeField] private int popUpTextPoolSize = 6;
    private GameObjectPooling popUpTextPool;  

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
    [SerializeField] private GameObject hitFX00Prefab;
    private Transform hitFX00Parent;
    [SerializeField] private int hitFXPoolSize = 5;
    private GameObjectPooling hitFX00Pool;

    [Space]
    [SerializeField] private GameObject hitFXCriticalPrefab;
    private Transform hitFXCriticalParent;
    [SerializeField] private int hitFXCriticalPoolSize = 2;
    private GameObjectPooling hitFXCriticalPool;
    private GameObject myHealthBar;

    protected virtual void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
        defaultMaterial = spriteRenderer.material;   
        player = PlayerManager.instance.player;

        hitFX00Parent = new GameObject(name + "HitFX00Holder").transform;
        hitFX00Pool = new GameObjectPooling(hitFX00Prefab, hitFXPoolSize, hitFX00Parent);

        hitFXCriticalParent = new GameObject(name +"HitFXCriticalHolder").transform;
        hitFXCriticalPool = new GameObjectPooling(hitFXCriticalPrefab, hitFXCriticalPoolSize, hitFXCriticalParent);

        popUpTextParent = new GameObject(name + "PopUpTextHolder").transform;
        popUpTextPool = new GameObjectPooling(popUpTextPrefab, popUpTextPoolSize, popUpTextParent);

        myHealthBar = GetComponentInChildren<UI_HealthBar>().gameObject;
    }

    private void Update()
    {
        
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

    public void MakeTransparent(bool transparent)
    {
        if (transparent)
        {
            myHealthBar.SetActive(false);
            spriteRenderer.color = Color.clear;
        }
        else
        {
            myHealthBar.SetActive(true);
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
}
