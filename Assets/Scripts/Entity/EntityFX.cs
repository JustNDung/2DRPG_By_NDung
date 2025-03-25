using System.Collections;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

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
    private GameObjectPooling hitFXPool;
    
    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
        defaultMaterial = spriteRenderer.material;   
        hitFXPool = new GameObjectPooling(hitFXPrefab, hitFXPoolSize);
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

    public void CreateHitFX(Transform target)
    {
        float randomZRotation = Random.Range(-90, 90);
        float xPosition = Random.Range(-0.5f, 0.5f);
        float yPosition = Random.Range(-0.5f, 0.5f);

        GameObject hitFX = hitFXPool.GetAndReturnAfter(.5f);
        hitFX.transform.position = target.position + new Vector3(xPosition, yPosition, 0);
        hitFX.transform.rotation = Quaternion.Euler(0, 0, randomZRotation);
    }
}
