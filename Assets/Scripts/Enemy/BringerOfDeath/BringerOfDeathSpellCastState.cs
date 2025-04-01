using UnityEngine;

public class BringerOfDeathSpellCastState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;

    public BringerOfDeathSpellCastState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }
}
