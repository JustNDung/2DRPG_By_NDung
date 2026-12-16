using UnityEngine;
using UnityEngine.UI;
public class UI_HealthBar : MonoBehaviour
{
    private Entity entity;
    private CharacterStats characterStats;
    private RectTransform rectTransform;
    private Slider slider;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
        characterStats = GetComponentInParent<CharacterStats>();
        slider = GetComponentInChildren<Slider>(true);
        rectTransform = GetComponent<RectTransform>();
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
            
        if (characterStats != null && slider != null)
        {
            characterStats.onHealthChanged += UpdateHealthUI;
            UpdateHealthUI();
        }
    }
}
