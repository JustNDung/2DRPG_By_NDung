using UnityEngine;

public class ItemEffect : ScriptableObject
{
    [TextArea] 
    
    public string effectDescription;
    public virtual void ExecuteEffect(Transform enemyPosition) {
        Debug.Log("Effect executed");
    }
}
