using UnityEngine;

public class ArcherDeadState : EnemyState
{
    private Enemy_Archer enemyArcher;
    public ArcherDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Archer enemyArcher) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyArcher = enemyArcher;
    }

    public override void Enter()
    {
        base.Enter();
        enemyArcher.anim.SetBool(enemyArcher.lastAnimBoolName, true);
        enemyArcher.anim.speed = 0;
        enemyArcher.cd.enabled = false;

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

