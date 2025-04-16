using UnityEngine;

public class EDWDeadState : EnemyState
{
    private Enemy_EvilDarkWizard enemyEDW;
    public EDWDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {
        base.Enter();
        enemyEDW.anim.SetBool(enemyEDW.lastAnimBoolName, true);
        enemyEDW.anim.speed = 0;
        enemyEDW.cd.enabled = false;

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
