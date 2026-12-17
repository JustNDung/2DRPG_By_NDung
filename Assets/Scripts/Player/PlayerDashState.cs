using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
    : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.skillManager.dash.CloneOnDash();
        // player.skillManager.clone.CreateClone(player.transform, Vector3.zero);
        stateTimer = player.dashDuration;

        player.characterStats.MakeInvincible(true);
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.dashSpeed * player.dashDir, 0);
        if (!player.IsGroundedDetected() && player.IsWallDetected()) {
            stateMachine.ChangeState(player.wallSlideState);
            return;
        }
        if (stateTimer < 0) {
            stateMachine.ChangeState(player.IsGroundedDetected() ? player.idleState : player.airState);
            return;
        }   

        player.playerFX.CreateAfterImage();
        
    }

    public override void Exit()
    {
        base.Exit();
        player.skillManager.dash.CloneOnArrival();
        player.SetVelocity(0, rb.linearVelocity.y);

        player.characterStats.MakeInvincible(false);
    }

    
}
