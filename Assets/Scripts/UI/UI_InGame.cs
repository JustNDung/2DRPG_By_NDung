using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider slider;
    [SerializeField] private Image dashImage;
    [SerializeField] private Image parryImage;
    [SerializeField] private Image crystalImage;
    [SerializeField] private Image swordImage;
    [SerializeField] private Image blackHoleImage;
    [SerializeField] private Image flaskImage;

    [Header("Souls")]
    [SerializeField] private TextMeshProUGUI currentSouls;
    [SerializeField] private float soulsAmount;
    [SerializeField] private float increaseRate = 100;
    private SkillManager skills;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerStats != null) {
            playerStats.onHealthChanged += UpdateHealthUI;
        }

        skills = SkillManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSoulsUI();

        if (Input.GetKeyDown(KeyCode.LeftShift) && skills.dash.dashUnlocked)
        {
            SetCooldownOf(dashImage);
        }

        if (Input.GetKeyDown(KeyCode.Q) && skills.parry.parryUnlocked)
        {
            SetCooldownOf(parryImage);
        }

        if (Input.GetKeyDown(KeyCode.F) && skills.crystal.crystalUnlocked)
        {
            SetCooldownOf(crystalImage);
        }

        if (Input.GetKeyDown(KeyCode.Mouse1) && skills.sword.swordUnlocked)
        {
            SetCooldownOf(swordImage);
        }

        if (Input.GetKeyDown(KeyCode.R) && skills.blackHole.blackHoleUnlocked)
        {
            SetCooldownOf(blackHoleImage);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) && Inventory.instance.GetEquipment(EquipmentType.Flask) != null)
        {
            SetCooldownOf(flaskImage);
        }

        CheckCooldownOf(dashImage, skills.dash.cooldown);
        CheckCooldownOf(parryImage, skills.parry.cooldown);
        CheckCooldownOf(crystalImage, skills.crystal.cooldown);
        CheckCooldownOf(swordImage, skills.sword.cooldown);
        CheckCooldownOf(blackHoleImage, skills.blackHole.cooldown);

        CheckCooldownOf(flaskImage, Inventory.instance.flaskCooldown);
    }

    private void UpdateSoulsUI()
    {
        if (soulsAmount < PlayerManager.instance.CurrentCurrencyAmount())
        {
            soulsAmount += increaseRate * Time.deltaTime;
        }
        else
        {
            soulsAmount = PlayerManager.instance.CurrentCurrencyAmount();
        }

        currentSouls.text = ((int)soulsAmount).ToString();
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
