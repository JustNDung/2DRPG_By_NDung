using UnityEngine;

public class ShadyDeadState : EnemyState
{
    private Enemy_Shady enemyShady;
    public ShadyDeadState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Shady enemyShady) 
        : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyShady = enemyShady;
    }

    public override void Enter()
    {
        base.Enter();
        enemyShady.anim.SetBool(enemyShady.lastAnimBoolName, true);
        enemyShady.anim.speed = 0;
        enemyShady.cd.enabled = false;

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
