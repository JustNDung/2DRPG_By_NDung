using UnityEngine;

public class LizardDeadState : EnemyState
{
    private Enemy_Lizard enemyLizard;
    public LizardDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Lizard enemyLizard) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyLizard = enemyLizard;
    }

    public override void Enter()
    {
        base.Enter();
        enemyLizard.anim.SetBool(enemyLizard.lastAnimBoolName, true);
        enemyLizard.anim.speed = 0;
        enemyLizard.cd.enabled = false;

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
