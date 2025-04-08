using UnityEngine;


[CreateAssetMenu(menuName = "Ailments/Chill")]
public class ChillEffect : AilmentEffect
{
    public float slowAmount;

    public override bool CanApply(GameObject target)
    {
        var handler = target.GetComponent<StatusHandler>();
        return handler != null && !handler.HasAilment(ailmentType);
    }

    public override void ApplyInitialEffect(GameObject target, GameObject source)
    {
        target.GetComponent<EntityFX>()?.ChillFxFor(duration);
        target.GetComponent<Entity>()?.SlowEntityBy(slowAmount, duration);
        
    }

    public override void TickEffect(GameObject target)
    {
        // Optional: You can add additional effects here if needed
        // For example, you could reduce the target's speed further or apply other effects
    }

    public override void EndEffect(GameObject target)
    {
        Debug.Log("❄️ Chill effect ended");
    }
}