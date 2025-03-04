using UnityEngine;

[CreateAssetMenu(fileName = "Heal effect", menuName = "Data/Item effect/Heal effect")]
public class Heal_Effect : ItemEffect
{
    [Range(0f, 1f)]
    [SerializeField] private float healPercentage;
    public override void ExecuteEffect(Transform enemyPosition) {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        float healAmount = playerStats.GetMaxHp() * healPercentage;
        playerStats.IncreaseHealthBy(healAmount);
    }
}
