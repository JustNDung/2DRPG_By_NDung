using UnityEngine;


[CreateAssetMenu(fileName = "Thunder Strike Effect", menuName = "Data/Item effect/Thunder Strike")]
public class ThunderStrike_Effect : ItemEffect
{
    [SerializeField] private GameObject thunderStrikePrefab;
    public override void ExecuteEffect(Transform enemyPosition) {
        GameObject thunderStrike = Instantiate(thunderStrikePrefab, enemyPosition.position, Quaternion.identity);
        Destroy(thunderStrike, 1f); 
    }
}
