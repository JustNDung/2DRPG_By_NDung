using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerStats : CharacterStats
{
    private Player player;

    [Range(0f, 1f)]
    [SerializeField] private float hpPercentageToApplyKnockback = 0.3f;
    [SerializeField] private Vector2 knockbackPower = new Vector2(10, 10);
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

        if (isDead) return;

        if (damage > GetMaxHp() * hpPercentageToApplyKnockback)
        {
            player.SetupKnockbackPower(knockbackPower);
            player.playerFX.ScreenShake(player.playerFX.shakeHighDamage);

            int randomSound = Random.Range(34, 35);
            AudioManager.instance.PlaySFX(randomSound, null);
            
            Debug.Log("Player is knocked back");
        }

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);
        if (currentArmor != null) currentArmor.Effect(player.transform);
    }

    public override void OnEvasion()
    {
        Debug.Log("Player avoid attack");
        player.skillManager.dodge.CreateMirageOnDodge();
    }

    public void CloneDoDamage(CharacterStats target, float multiplier)
    {
        if (!target || target.isDead || target.isInvincible || CanAvoidAttack(target))
        {
            return;
        }

        DoPhysicalDamage(target, multiplier);
        DoMagicalDamage(target);
    }

    private void DoPhysicalDamage(CharacterStats target, float multiplier)
    {
        float totalDamage = physicalDamage.GetValue() + strength.GetValue();

        if (multiplier > 0)
        {
            totalDamage *= multiplier;
        }

        totalDamage = CalculateTotalDamageWithArmor(target, totalDamage);
        // Trừ giáp trước rồi mới nhân thêm % chí mạng nếu có.
        if (CanCrit())
        {
            totalDamage = CalculateTotalDamageWithCritical(totalDamage);
        }
        target.TakeDamage(totalDamage);
    }
}
