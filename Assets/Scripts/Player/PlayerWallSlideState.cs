using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player player, PlayerStateMachine stateMachine, string animBoolName) 
    : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Space)) {
            stateMachine.ChangeState(player.wallJumpState);
            return;
        }

        if (xInput != 0) {
            if (player.facingDirection != xInput) {
                stateMachine.ChangeState(player.IsGroundedDetected() ? player.idleState : player.airState);
                return;
            }
        }

        if (player.IsGroundedDetected() || !player.IsWallDetected()) {
            stateMachine.ChangeState(player.IsGroundedDetected() ? player.idleState : player.airState);
            return;
        }

        if (yInput < 0) {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        } else {
            rb.linearVelocity = new Vector2(0, Mathf.Max(-3f, rb.linearVelocity.y));
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
