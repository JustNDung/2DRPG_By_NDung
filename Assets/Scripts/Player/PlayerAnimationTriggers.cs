using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    [SerializeField] private int sfxIndex = 2;
    private Player player => GetComponentInParent<Player>();
    private void AnimationTrigger() {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        if (player.stateMachine.currentState != player.primaryAttackState || player.characterStats.isDead) return;
        AudioManager.instance.PlaySFX(sfxIndex, null);
        Collider2D[] detectedObjects =
            Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);
        foreach (var detectedObject in detectedObjects)
        {
            // Phải đánh trúng enemy mới dùng đc effect
            // Có thể thay đổi logic trên để dùng effect thoải mái
            if (detectedObject.TryGetComponent(out Enemy enemy))
            {
                if (enemy.TryGetComponent(out EnemyStats target))
                {
                    if (player.characterStats.GetComponent<IDamageDealer>() != null)
                    {
                        player.characterStats.DoDamage(target);
                    }

                    var equipment = Inventory.instance?.GetEquipment(EquipmentType.Weapon);
                    if (equipment != null)
                    {
                       equipment.Effect(target.transform);
                    }            
                }
        
            }
        }
    }

    private void ThrowSword()
    {
        if (!player.sword && !player.characterStats.isDead) SkillManager.instance.sword.CreateSword();
    }
}
