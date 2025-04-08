using UnityEngine;
[CreateAssetMenu(menuName = "Ailments/Ignite")]
public class IgniteEffect : AilmentEffect
{
    public float dps;

    public override bool CanApply(GameObject target)
    {
        var handler = target.GetComponent<StatusHandler>();
        return handler != null && !handler.HasAilment(ailmentType);
    }

    public override void ApplyInitialEffect(GameObject target, GameObject source)
    {
        target.GetComponent<EntityFX>()?.IgniteFxFor(duration);
    }

    public override void TickEffect(GameObject target)
    {
        target.GetComponent<CharacterStats>()?.TakeDamage(dps * tickInterval);
    }

    public override void EndEffect(GameObject target)
    {
        Debug.Log("🔥 Ignite ended");
    }
}
