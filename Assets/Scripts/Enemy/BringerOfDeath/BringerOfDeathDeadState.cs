using UnityEngine;

public class BringerOfDeathDeadState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;
    public BringerOfDeathDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }

    public override void Enter()
    {
        base.Enter();
        enemyBOD.anim.SetBool(enemyBOD.lastAnimBoolName, true);
        enemyBOD.anim.speed = 0;
        enemyBOD.cd.enabled = false;

        stateTimer = .15f;
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer > 0)
        {
            rb.linearVelocity = new Vector2(0, 10);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
