using UnityEngine;

public class Enemy_AnimationTriggers : MonoBehaviour
{
    private Enemy enemy => GetComponentInParent<Enemy>();
    private void AnimationTrigger() {
        enemy.AnimationFinishTrigger();
    }
    private void AttackTrigger()
    {
        Collider2D[] detectedObjects = Physics2D.OverlapCircleAll(
            enemy.attackCheck.position, enemy.attackCheckRadius
        );    
        foreach (var detectedObject in detectedObjects) {
            if (detectedObject.TryGetComponent(out Player player)) {
                PlayerStats target = player.GetComponent<PlayerStats>();
                
                if (target.isDead) return;
                if (enemy.characterStats.GetComponent<IDamageDealer>() != null)
                {
                    enemy.characterStats.DoDamage(target);
                }
            }
        }
    }

    private void SpecialAttackTrigger() {
        enemy.AnimationSpecialAttackTrigger();
    }
    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
