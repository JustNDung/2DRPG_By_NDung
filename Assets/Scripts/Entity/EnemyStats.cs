
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private ItemDrop itemDrop;
    public Stat soulsDropAmount;
    [SerializeField] private float defaultSoulsDropAmount = 100;    
    [Header("Level details")] [SerializeField] private int level;
    [Range(0f, 1f)] [SerializeField] private float percentageModifier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        soulsDropAmount.SetDefaultValue(defaultSoulsDropAmount);
        ApplyLevelModifiers();

        base.Start();

        enemy = GetComponent<Enemy>();
        itemDrop = GetComponent<ItemDrop>();
    }

    private void ApplyLevelModifiers()
    {
        Modify(physicalDamage);
        Modify(maxHp);
        Modify(armor);
        Modify(magicResistance);
        Modify(agility);
        Modify(intelligence);
        Modify(vitality);
        Modify(critChance);
        Modify(critPower);
        Modify(evasion);
        Modify(strength);
        

        //Modify(iceDamage);
        //Modify(lightningDamage);
        //Modify(fireDamage);

        Modify(soulsDropAmount);
    }

    private void Modify(Stat stat)
    {
        for (int i = 1; i < level; i++)
        {
            float modifier = stat.GetValue() * percentageModifier;
            
            stat.AddModifier(modifier);
        }
    }
    
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();

        PlayerManager.instance.currency += (int)soulsDropAmount.GetValue();
        itemDrop.GenerateDrop();

        Destroy(gameObject, 5f);
    }
}
