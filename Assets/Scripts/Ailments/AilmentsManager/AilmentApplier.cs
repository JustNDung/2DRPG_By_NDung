using UnityEngine;
using System.Collections.Generic;

public class AilmentApplier : MonoBehaviour
{
    public List<AilmentEffect> effects;

    public void ApplyTo(GameObject target)
    {
        var status = target.GetComponent<StatusHandler>();
        if (status == null) return;

        foreach (var effect in effects)
        {
            status.ApplyAilment(effect);
        }
    }
}
