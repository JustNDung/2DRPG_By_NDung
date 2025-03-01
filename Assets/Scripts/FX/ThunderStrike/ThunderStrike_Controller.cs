using UnityEngine;

public class ThunderStrike_Controller : MonoBehaviour
{
    protected PlayerStats playerStats;

    protected virtual void Start() {
        playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();        
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent(out Enemy enemy)) {
            EnemyStats target = enemy.GetComponent<EnemyStats>();
            playerStats.DoMagicalDamage(target);            
        }
    }
}
