using UnityEngine;

public class BlueState : StateInfo
{
    private void OnEnable()
    {
        ActivateAll();
    }
    
    private void OnDisable()
    {
        DeactivateAll();
    }

}
