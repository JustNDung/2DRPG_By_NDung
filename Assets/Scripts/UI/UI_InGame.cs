using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider slider;
    [SerializeField] private Image dashImage;
    [SerializeField] private float dashCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerStats != null) {
            playerStats.onHealthChanged += UpdateHealthUI;
        }

        dashCooldown = SkillManager.instance.dash.cooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift)) {
            SetCooldownOf(dashImage); 
        }
        CheckCooldownOf(dashImage, dashCooldown);
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHp();
        slider.value = playerStats.currentHp;
    }

    private void SetCooldownOf(Image image) {
        if (image.fillAmount <= 0) {
            image.fillAmount = 1;
        }
    }
    
    /// <summary>
    /// Updates the fill amount of the given image to reflect the cooldown progress.
    /// </summary>
    /// <param name="image">The UI image representing the cooldown.</param>
    /// <param name="cooldown">The total cooldown duration in seconds.</param>
    private void CheckCooldownOf(Image image, float cooldown) {
        if (image.fillAmount > 0) {
            image.fillAmount -= 1 / cooldown * Time.deltaTime;
        }
    }
}
