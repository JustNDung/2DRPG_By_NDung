using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public enum EquipmentType
{
    Weapon,
    Armor,
    Amulet,
    Flask
}
[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Equipment")]
public class ItemData_Equipment : ItemData
{
    public EquipmentType equipmentType;

    [Header("Unique effect")]
    public float itemCoolDown;
    public ItemEffect[] itemEffects;
    [Header("Major stats")] public float strength;
    public float agility;
    public float intelligence;
    public float vitality;

    [Header("Offensive stats")] public float damage;
    public float critChance;
    public float critPower;

    [Header("Defensive stats")] public float health;
    public float armor;
    public float evasion;
    public float magicResistance;

    [Header("Magic stats")] public float fireDamage;
    public float iceDamage;
    public float lightDamage;

    [Header("Craft requirements")]
    public List<InventoryItem> craftingMaterials;
    private int descriptionLength;
    [SerializeField] private int maxDescriptionLength = 5;

    public void Effect(Transform enemyPosition) {
        foreach (ItemEffect effect in itemEffects) {
            effect.Initialize();
            effect.ExecuteEffect(enemyPosition);
        }
    }

    public void AddModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.critChance.AddModifier(critChance);
        playerStats.critPower.AddModifier(critPower);

        playerStats.maxHp.AddModifier(health);
        playerStats.armor.AddModifier(armor);
        playerStats.evasion.AddModifier(evasion);
        playerStats.magicResistance.AddModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightDamage);
    }

    public void RemoveModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.critChance.RemoveModifier(critChance);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.maxHp.RemoveModifier(health);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evasion.RemoveModifier(evasion);
        playerStats.magicResistance.RemoveModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightDamage);
    }

    public override string GetDescription() {
        sb.Length = 0;
        descriptionLength = 0;

        AddItemDescription(strength, "Strength");
        AddItemDescription(agility, "Agility");
        AddItemDescription(intelligence, "Intelligence");
        AddItemDescription(vitality, "Vitality");

        AddItemDescription(damage, "Damage");
        AddItemDescription(critChance, "Crit Chance");
        AddItemDescription(critPower, "Crit Power");

        AddItemDescription(health, "Health");
        AddItemDescription(armor, "Armor");
        AddItemDescription(evasion, "Evasion");
        AddItemDescription(magicResistance, "Magic Resistance");

        AddItemDescription(fireDamage, "Fire Damage");
        AddItemDescription(iceDamage, "Ice Damage");
        AddItemDescription(lightDamage, "Lightning Damage");

        for (int i = 0; i < itemEffects.Length; i++) {
            if (itemEffects[i].effectDescription.Length > 0) {
                sb.AppendLine();
                sb.Append("Unique: " + itemEffects[i].effectDescription);
                descriptionLength++;
            }
        }

        if (descriptionLength < maxDescriptionLength) {
            for (int i = 0; i < maxDescriptionLength - descriptionLength; i++) {
                sb.AppendLine();
                sb.Append("");
            }
        } 

        return sb.ToString();
    }

    private void AddItemDescription(float value, string name) {
        if (value != 0) {
            if (sb.Length > 0) {
                sb.AppendLine();
            }

            if (value > 0) {
                sb.Append("+ " + value + " " + name);
            }
            descriptionLength++;
        }
    }
}
