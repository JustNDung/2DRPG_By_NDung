using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerStats : CharacterStats
{
    private Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        
        player = GetComponent<Player>();
    }
    
    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
    }

    protected override void Die()
    {
        base.Die();
        player.Die();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;
        PlayerManager.instance.currency = 0;
        
        GetComponent<ItemDrop>()?.GenerateDrop();
    }

    protected override void DecreaseHealthBy(float damage)
    {
        base.DecreaseHealthBy(damage);

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);
        if (currentArmor != null) currentArmor.Effect(player.transform);
    }

    public override void OnEvasion()
    {
        Debug.Log("Player avoid attack");
        player.skillManager.dodge.CreateMirageOnDodge();
    }

    public void CloneDoDamage(CharacterStats target, float multiplier) {
        if (CanAvoidAttack(target))
        {
            return;
        }

        float totalDamage = damage.GetValue() + strength.GetValue();
        
        if (multiplier > 0) {
            totalDamage *= multiplier;
        }
        
        totalDamage = CalculateTotalDamageWithArmor(target, totalDamage);
        // Trừ giáp trước rồi mới nhân thêm % chí mạng nếu có.
        if (CanCrit())
        {
            totalDamage = CalculateTotalDamageWithCritical(totalDamage);
        }
        target.TakeDamage(totalDamage);
        DoMagicalDamage(target);
    }
}
