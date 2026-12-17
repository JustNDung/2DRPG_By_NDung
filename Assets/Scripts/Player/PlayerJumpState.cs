using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
    : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SteerInAir(xInput);
        if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > player.jumpForce * .55f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce * .55f);

        if (rb.linearVelocity.y < 0f) {
            stateMachine.ChangeState(player.airState);
        }
    }
    
}
