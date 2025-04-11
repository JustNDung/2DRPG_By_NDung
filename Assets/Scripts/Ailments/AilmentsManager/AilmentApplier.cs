using UnityEngine;
using System.Collections.Generic;

public class AilmentApplier : MonoBehaviour
{
    public List<AilmentEffect> effects;

    [SerializeField] private GameObject source;

    public void ApplyTo(GameObject target)
    {
        var status = target.GetComponent<StatusHandler>();
        if (status == null) return;

        foreach (var effect in effects)
        {
            status.ApplyAilment(effect, source); 
        }
    }
}
