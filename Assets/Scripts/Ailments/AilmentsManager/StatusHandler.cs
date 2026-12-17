using UnityEngine;
using System.Collections.Generic;
public class StatusHandler : MonoBehaviour
{
    private class ActiveAilment
    {
        public AilmentEffect effect;
        public float timer;
        public float tickTimer;
    }

    private Dictionary<AilmentType, ActiveAilment> activeAilments = new();

    public void ApplyAilment(AilmentEffect effect, GameObject source)
    {
        AilmentType type = effect.ailmentType;

        if (!effect.CanApply(gameObject)) return;

        if (!activeAilments.ContainsKey(type))
        {
            activeAilments[type] = new ActiveAilment
            {
                effect = effect,
                timer = effect.duration,
                tickTimer = 0
            };
            effect.ApplyInitialEffect(gameObject, source); // Pass the source as the game object itself
        }
        else
        {
            // refresh duration
            activeAilments[type].timer = effect.duration;
        }
    }

    public bool HasAilment(AilmentType type) => activeAilments.ContainsKey(type);

    private void Update()
    {
        if (activeAilments.Count == 0 || Time.timeScale == 0) return;
        var keys = new List<AilmentType>(activeAilments.Keys);

        foreach (var key in keys)
        {
            var data = activeAilments[key];
            data.timer -= Time.deltaTime;
            data.tickTimer -= Time.deltaTime;

            if (data.tickTimer <= 0)
            {
                data.effect.TickEffect(gameObject);
                data.tickTimer = data.effect.tickInterval;
            }

            if (data.timer <= 0)
            {
                data.effect.EndEffect(gameObject);
                activeAilments.Remove(key);
            }
        }
    }
}
