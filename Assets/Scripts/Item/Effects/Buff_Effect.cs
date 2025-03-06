using UnityEngine;


[CreateAssetMenu(fileName = "Buff effect", menuName = "Data/Item effect/Buff effect")]
public class Buff_Effect : ItemEffect
{
    private PlayerStats playerStats;
    [SerializeField] private StatType buffType;
    [SerializeField] private float buffAmount;
    [SerializeField] private float buffDuration;
    public override void ExecuteEffect(Transform enemyPosition) {
        playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();
        playerStats.IncreaseStatBy(buffAmount, buffDuration, playerStats.StatOfType(buffType));
    }
    
}
