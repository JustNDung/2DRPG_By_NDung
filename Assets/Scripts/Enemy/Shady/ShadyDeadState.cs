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
    }

    public override void Update()
    {
        base.Update();
        
        if (triggerCalled) {
            enemyShady.SelfDestroy();
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
