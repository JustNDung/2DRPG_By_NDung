using UnityEngine;

public class BlueState : StateInfo
{
    private void OnEable()
    {
        ActivateAll();
    }
    
    private void OnDisable()
    {
        DeactivateAll();
    }

}
