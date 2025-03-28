using UnityEngine;

public class SlimeDeadState : EnemyState
{
    private Enemy_Slime enemySlime;
    public SlimeDeadState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_Slime enemySlime)
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemySlime = enemySlime;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Enter()
    {
        base.Enter();
        enemySlime.anim.SetBool(enemySlime.lastAnimBoolName, true);
        enemySlime.anim.speed = 0;
        enemySlime.cd.enabled = false;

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
