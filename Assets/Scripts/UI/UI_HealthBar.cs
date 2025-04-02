using System;
using UnityEngine;
using UnityEngine.UI;
public class UI_HealthBar : MonoBehaviour
{
    private Entity entity => GetComponentInParent<Entity>();
    private CharacterStats characterStats => GetComponentInParent<CharacterStats>();
    private RectTransform rectTransform;
    private Slider slider;

    private void Start()
    {
        slider = GetComponentInChildren<Slider>();
        rectTransform = GetComponent<RectTransform>();
        
        entity.onFlipped += FlipUI;
        characterStats.onHealthChanged += UpdateHealthUI;
        UpdateHealthUI();
    }
    
    private void UpdateHealthUI()
    {
        slider.maxValue = characterStats.GetMaxHp();
        slider.value = characterStats.currentHp;
    }

    private void FlipUI()
    {
        rectTransform.Rotate(0, 180, 0);
    }

    private void OnDisable()
    {
        if (entity != null)
            entity.onFlipped -= FlipUI;
            
        if (characterStats != null)
            characterStats.onHealthChanged -= UpdateHealthUI;
    }

    private void OnEnable()
    {
        if (entity != null)
            entity.onFlipped += FlipUI;
            
        if (characterStats != null)
            characterStats.onHealthChanged += UpdateHealthUI;
    }
}
