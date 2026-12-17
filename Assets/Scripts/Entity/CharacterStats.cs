using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public enum StatType {
    Strength,
    Agility,
    Intelligence,
    Vitality,
    PhysicalDamage,
    MagicalDamage,
    CritChance,
    CritPower,
    Health,
    Armor,
    Evasion,
    MagicResistance,
    
}
public class CharacterStats : MonoBehaviour, IDamageable, IDamageDealer
{
    private AilmentApplier ailmentApplier;
    private StatusHandler status;
    private new Collider2D collider;
    private EntityFX entityFX;
    [Header("Major stats")]
    public Stat strength; // 1 point increase damage by 1 and crit power by 1%
    public Stat agility; // 1 point increase evasion by 1% and crit chance by 1%
    public Stat intelligence; // 1 point increase magic damage by 1 and magic resistance by 3
    public Stat vitality; // 1 point increase health by 3 or 5 points
    [SerializeField] public float healthIncreasePerVitality = 5;

    [Header("Defensive stats")] 
    public Stat maxHp;
    public Stat armor;
    public Stat evasion;
    public Stat magicResistance;

    [Header("Magic stats")]
    public float magicDamageIncreasePerIntelligence = 3;
    
    [Header("Offensive stats")] 
    [SerializeField] private float defaultCritChance = 150;
    public Stat physicalDamage;
    public Stat magicalDamage;
    public Stat critChance;
    public Stat critPower;
    
    [SerializeField] private float evasionBoostWhenShocked = 20;
    [SerializeField] private float armorReductionWhenChilled = 0.8f;
    
    public float currentHp;
    public System.Action onHealthChanged;
    public bool isDead {get; private set;}
    public bool isInvincible {get; private set;}
    private bool isVulnerable;
    [SerializeField] private float vulnerableDamageMutiplier = 1.1f;
    protected virtual void Start()
    {
        critChance.SetDefaultValue(defaultCritChance);
        currentHp = GetMaxHp();
        onHealthChanged?.Invoke();
        
        entityFX = GetComponent<EntityFX>();
        collider = GetComponent<Collider2D>();
        ailmentApplier = GetComponent<AilmentApplier>();
        status = GetComponent<StatusHandler>();
    }

    protected virtual void Update()
    {
        
    }

    public void MakeVulnerableFor(float duration) {
        StartCoroutine(VulnerableCoroutine(duration));
    }

    private IEnumerator VulnerableCoroutine(float duration) {
        isVulnerable = true;
        yield return new WaitForSeconds(duration);
        isVulnerable = false;
    }
    public virtual void IncreaseStatBy(float modifier, float duration, Stat statToModify) {
        StartCoroutine(StatModifyCoroutine(modifier, duration, statToModify));
    }

    private IEnumerator StatModifyCoroutine(float modifier, float duration, Stat statToModify) {
        statToModify.AddModifier(modifier);
        yield return new WaitForSeconds(duration);
        statToModify.RemoveModifier(modifier);
    }

    public virtual void DoDamage(CharacterStats target)
    {
        if (!target || target.isDead || target.isInvincible || CanAvoidAttack(target))
        {
            return; 
        }

        target.GetComponent<Entity>().SetupKnockbackDir(transform);

        // Treat a weapon strike as a single impact, including its magic component.
        float damage = PhysicalDamage(target) + CalculateTotalMagicalDamage(target);
        if (ailmentApplier) ailmentApplier.ApplyTo(target.gameObject);
        target.TakeDamage(damage);
    }

    private float PhysicalDamage(CharacterStats target) {

        float totalPhysicalDamage = physicalDamage.GetValue() + strength.GetValue();
        
        totalPhysicalDamage = CalculateTotalDamageWithArmor(target, totalPhysicalDamage);
        // Trừ giáp trước rồi mới nhân thêm % chí mạng nếu có.

        bool criticalStrike = false;
        if (CanCrit())
        {
            totalPhysicalDamage = CalculateTotalDamageWithCritical(totalPhysicalDamage);
            criticalStrike = true;
        }

        target.GetComponent<EntityFX>().CreateHitFX(target.transform, criticalStrike);

        return totalPhysicalDamage;
    }
    
    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;
    }

    #region Magical Damage and Ailments
    public virtual void DoMagicalDamage(CharacterStats target)
    {
        if (!target || target.isDead || target.isInvincible) return;
        float totalMagicalDamage = CalculateTotalMagicalDamage(target);
        if (ailmentApplier) ailmentApplier.ApplyTo(target.gameObject);
        target.TakeDamage(totalMagicalDamage);
    }

    private float CalculateTotalMagicalDamage(CharacterStats target)
    {
        float totalMagicalDamage = magicalDamage.GetValue() + intelligence.GetValue() * magicDamageIncreasePerIntelligence
                    - target.magicResistance.GetValue();
        totalMagicalDamage = Mathf.Clamp(totalMagicalDamage, 0, float.MaxValue);
        return totalMagicalDamage;
    }

    #endregion

    #region Calculate character stats

    public virtual void TakeDamage(float damage)
    {
        if (isDead || isInvincible || damage <= 0) return;
        DecreaseHealthBy(damage);
        
        GetComponent<Entity>().DamageImpact();
        entityFX.StartCoroutine("FlashFX");
        
        if (currentHp <= 0)
        {
            Die();
        }

        onHealthChanged?.Invoke();
    }

    public virtual void OnEvasion() {

    }
    
    protected bool CanAvoidAttack(CharacterStats target)
    {
        float totalEvasion = CalculateTotalEvasion(target);

        if (Random.Range(0, 100) < totalEvasion)
        {
            Debug.Log("Missed");
            target.OnEvasion();
            return true;
        }

        return false;
    }

    private float CalculateTotalEvasion(CharacterStats target)
    {
        float totalEvasion = target.evasion.GetValue() + target.agility.GetValue();

        if (status)
        {
            if (status.HasAilment(AilmentType.Shock))
            {
                totalEvasion += evasionBoostWhenShocked;
            }
        }

        return totalEvasion;
    }

    protected bool CanCrit()
    {
        float totalCritChance = critChance.GetValue() + agility.GetValue();
        
        if (Random.Range(0, 100) < totalCritChance)
        {
            return true;
        }

        return false;
    }
    
    protected virtual void DecreaseHealthBy(float damage)
    {
        if (isVulnerable) {
            damage *= vulnerableDamageMutiplier;
        }

        if (damage > 0) {
            entityFX.CreatePopUpText(Mathf.CeilToInt(damage).ToString());
        }
        currentHp = Mathf.Max(0, currentHp - damage);
        // giảm máu chir là giảm máu đơn thuaanf thôi chứ ko apply effect.
    }

    public virtual void IncreaseHealthBy(float amount)
    {
        if (isDead) return;
        currentHp += amount;

        if (currentHp > GetMaxHp()) {
            currentHp = GetMaxHp();
        }

        if (onHealthChanged != null) {
            onHealthChanged();
        }
    }

    protected float CalculateTotalDamageWithCritical(float damage)
    {
        float totalCritPower = (critPower.GetValue() + strength.GetValue()) * .01f; 
        float totalDamage = damage * Mathf.Max(1.25f, totalCritPower);

        return totalDamage;
    }
    
    protected float CalculateTotalDamageWithArmor(CharacterStats target, float totalDamage)
    {
        if (target.status && target.status.HasAilment(AilmentType.Chill))
        {
            totalDamage -= target.armor.GetValue() * armorReductionWhenChilled;
        }
        else
        {
            totalDamage -= target.armor.GetValue();
        }
        totalDamage = Mathf.Clamp(totalDamage, 0, float.MaxValue);
        return totalDamage;
    }
    
    public float GetMaxHp()
    {
        return maxHp.GetValue() 
               + vitality.GetValue() * healthIncreasePerVitality;
    }

    #endregion

    public void KillEntity() {
        if (!isDead) {
            Die();
        }
    }

    public void MakeInvincible(bool isInvincible) {
        this.isInvincible = isInvincible;
    }
    public Stat GetStat(StatType statType) {
        switch (statType) {
            case StatType.Strength:
                return strength;
            case StatType.Agility:
                return agility;
            case StatType.Intelligence:
                return intelligence;
            case StatType.Vitality:
                return vitality;
            case StatType.PhysicalDamage:
                return physicalDamage;
            case StatType.MagicalDamage:
                return magicalDamage;
            case StatType.CritChance:
                return critChance;
            case StatType.CritPower:
                return critPower;
            case StatType.Health:
                return maxHp;
            case StatType.Armor:
                return armor;
            case StatType.Evasion:
                return evasion;
            case StatType.MagicResistance:
                return magicResistance;
            default:
                return null;
        }
    }
}
