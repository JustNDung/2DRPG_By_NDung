using UnityEngine;


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Item effect")]
public class ItemEffect : ScriptableObject
{

    [SerializeField] protected GameObject prefab;
    private GameObjectPooling pool;
    [SerializeField] private int poolSize = 5;

    public virtual void Initialize() {
        pool = new GameObjectPooling(prefab, poolSize);
    }
    public virtual void ExecuteEffect(Transform enemyPosition) {
        Debug.Log("Effect executed");
    }
}
