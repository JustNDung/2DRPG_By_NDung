using UnityEngine;
public class MultiPhaseSkillHandler
{
    private float lastPressTime;
    private float nextAvailableTime;
    private int pressCount = 0;

    private readonly GameObject owner;
    private readonly MultiPhaseSkillSO skillSO;

    public MultiPhaseSkillHandler(GameObject owner, MultiPhaseSkillSO skillSO)
    {
        this.owner = owner;
        this.skillSO = skillSO;
    }

    public void TryActivate()
    {
        float currentTime = Time.time;

        if (currentTime < nextAvailableTime)
        {
            Debug.Log("Skill on cooldown.");
            return;
        }

        // Reset nếu thời gian giữa các lần nhấn quá lâu
        if (pressCount > 0 && currentTime - lastPressTime > skillSO.pressWindow)
        {
            Debug.Log("Press timeout. Resetting.");
            pressCount = 0;
        }

        lastPressTime = currentTime;
        skillSO.OnPhase(pressCount, owner);

        pressCount++;

        if (pressCount >= skillSO.totalPhases)
        {
            pressCount = 0;
            nextAvailableTime = currentTime + skillSO.cooldown;
        }
    }

    public void Update()
    {
        if (pressCount > 0 && Time.time - lastPressTime > skillSO.pressWindow)
        {
            Debug.Log("Phase window expired.");
            pressCount = 0;
        }
    }

    public bool IsOnCooldown()
    {
        return Time.time < nextAvailableTime;
    }
}
