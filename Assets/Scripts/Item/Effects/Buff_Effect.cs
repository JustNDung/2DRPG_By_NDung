using UnityEngine;

public enum StatType {
    Strength,
    Agility,
    Intelligence,
    Vitality,
    Damage,
    CritChance,
    CritPower,
    Health,
    Armor,
    Evasion,
    MagicResistance,
    FireDamage,
    IceDamage,
    LightningDamage
}
[CreateAssetMenu(fileName = "Buff effect", menuName = "Data/Item effect/Buff effect")]
public class Buff_Effect : ItemEffect
{
    private PlayerStats playerStats;
    [SerializeField] private StatType buffType;
    [SerializeField] private float buffAmount;
    [SerializeField] private float buffDuration;
    public override void ExecuteEffect(Transform enemyPosition) {
        playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();
        playerStats.IncreaseStatBy(buffAmount, buffDuration, StatToModify());
    }
    private Stat StatToModify() {
        switch (buffType) {
            case StatType.Strength:
                return playerStats.strength;
            case StatType.Agility:
                return playerStats.agility;
            case StatType.Intelligence:
                return playerStats.intelligence;
            case StatType.Vitality:
                return playerStats.vitality;
            case StatType.Damage:
                return playerStats.damage;
            case StatType.CritChance:
                return playerStats.critChance;
            case StatType.CritPower:
                return playerStats.critPower;
            case StatType.Health:
                return playerStats.maxHp;
            case StatType.Armor:
                return playerStats.armor;
            case StatType.Evasion:
                return playerStats.evasion;
            case StatType.MagicResistance:
                return playerStats.magicResistance;
            case StatType.FireDamage:
                return playerStats.fireDamage;
            case StatType.IceDamage:
                return playerStats.iceDamage;
            case StatType.LightningDamage:
                return playerStats.lightningDamage;
            default:
                return null;
        }
    }
}
