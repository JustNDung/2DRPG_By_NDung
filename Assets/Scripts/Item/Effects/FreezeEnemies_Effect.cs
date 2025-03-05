using UnityEngine;

[CreateAssetMenu(fileName = "Freeze enemies effect", menuName = "Data/Item effect/Freeze enemies")]
public class FreezeEnemies_Effect : ItemEffect
{
    [SerializeField] private float duration;
    [SerializeField] private float freezeRadius = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float maxHpPercentagaToActivate = 0.1f;
    
    public override void ExecuteEffect(Transform _transform) {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerStats.currentHp > playerStats.GetMaxHp() * maxHpPercentagaToActivate) {
            return;
        }

        if (!Inventory.instance.CanUseArmor()) {
            return;
        }

        Collider2D[] detectedObjects = Physics2D.OverlapCircleAll(
            _transform.position
            , freezeRadius
        );   
        foreach (var detectedObject in detectedObjects)
        {
            if (detectedObject.TryGetComponent(out Enemy enemy))
            {
                enemy.FreezeTimeFor(duration);
            }
        }
    }
}
