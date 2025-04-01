using UnityEngine;

public class BringerOfDeathTeleportState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;

    public BringerOfDeathTeleportState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }
    
}
