using UnityEngine;

public class EFWDeadState : EnemyState
{
    private Enemy_EvilFireWizard enemyEFW;
    public EFWDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilFireWizard enemyEFW) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEFW = enemyEFW;
    }

    public override void Enter()
    {
        base.Enter();
        enemyEFW.anim.SetBool(enemyEFW.lastAnimBoolName, true);
        enemyEFW.anim.speed = 0;
        enemyEFW.cd.enabled = false;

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
