using UnityEngine;

public abstract class AilmentEffect : ScriptableObject
{
    public AilmentType ailmentType;
    public float duration;
    public float tickInterval = 1f;

    public abstract bool CanApply(GameObject target);
    public virtual void ApplyInitialEffect(GameObject target, GameObject source) { }
    
    public virtual void TickEffect(GameObject target) { }

    public virtual void EndEffect(GameObject target) { }
}
