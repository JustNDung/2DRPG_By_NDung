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
    private int displayed = -1;

    private void Start()
    {
        skills = SkillManager.instance;
        if (Ashfall.ChapterSession.Active) soulsAmount = 0;
        var counter = currentSouls.rectTransform;
        counter.anchoredPosition = new Vector2(-36, counter.anchoredPosition.y);
        // Four skills share a layout group. The two smaller slots are its siblings.
        Dock(dashImage.transform.parent.parent as RectTransform, 0);
        Dock(parryImage.transform.parent as RectTransform, -258);
        Dock(flaskImage.transform.parent as RectTransform, 258);
        if (playerStats == null) return;
        playerStats.onHealthChanged += UpdateHealthUI;
        UpdateHealthUI();
    }

    private void Dock(RectTransform slot, float x)
    {
        if (slot == null || slot.parent != transform) return;
        slot.anchorMin = slot.anchorMax = new Vector2(.5f, 0);
        slot.anchoredPosition = new Vector2(x, 78);
    }

    private void OnDestroy()
    {
        if (playerStats != null) playerStats.onHealthChanged -= UpdateHealthUI;
    }

    private void LateUpdate()
    {
        if (!SaveManager.isLoaded) return;
        soulsAmount = Mathf.MoveTowards(soulsAmount, PlayerManager.instance.CurrentCurrencyAmount(), increaseRate * Time.deltaTime);
        if ((int)soulsAmount != displayed)
        {
            displayed = (int)soulsAmount;
            currentSouls.text = displayed.ToString();
        }

        ShowCooldown(dashImage, skills.dash);
        ShowCooldown(parryImage, skills.parry);
        ShowCooldown(crystalImage, skills.crystal);
        ShowCooldown(swordImage, skills.sword);
        ShowCooldown(blackHoleImage, skills.blackHole);
        var inventory = Inventory.instance;
        flaskImage.fillAmount = Fraction(inventory.FlaskRemaining, inventory.flaskCooldown);
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHp();
        slider.value = playerStats.currentHp;
    }

    private static void ShowCooldown(Image image, Skill skill) =>
        image.fillAmount = Fraction(skill.cooldownTimer, skill.cooldown);

    private static float Fraction(float remaining, float duration) =>
        duration > 0 ? Mathf.Clamp01(remaining / duration) : 0;
}
