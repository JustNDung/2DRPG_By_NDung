using UnityEngine;

public class PlayerCatchSwordState : PlayerState
{
    private Transform sword;
    public PlayerCatchSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
        : base(_player, _stateMachine, _animBoolName)
    {
    }


    public override void Enter()
    {
        base.Enter();
        sword = player.sword.transform;

        player.entityFX.PlayDustFX();
        player.entityFX.ScreenShake(player.entityFX.shakeSwordImpact);
         
        if (player.transform.position.x > sword.position.x && player.facingDirection == 1)
        {
            player.Flip();
        } 
        else if (player.transform.position.x < sword.position.x && player.facingDirection == -1)
        {
            player.Flip();
        }

        rb.linearVelocity = new Vector2(player.swordReturnImpact * -player.facingDirection, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        if (triggeredCalled)
        {
            stateMachine.ChangeState(player.idleState); 
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine("BusyFor", .1f);
    }
}
