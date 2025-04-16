
using UnityEngine;

public class EDWJumpState : EnemyState
{
    private Enemy_EvilDarkWizard enemyEDW;
    public Transform player;     // Mục tiêu có thể di chuyển
    public float height = 5f;    // Chiều cao cực đại
    public float duration = 1f;  // Thời gian thực hiện cú nhảy\

    public EDWJumpState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {   
        base.Enter();
        player = PlayerManager.instance.player.transform;

        enemyEDW.Jump(player);
    
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        enemyEDW.anim.SetFloat("yVelocity", rb.linearVelocity.y);

        if (rb.linearVelocity.y < 0f) {
            stateMachine.ChangeState(enemyEDW.airState);
        }
    }
}
