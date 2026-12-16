using UnityEngine;

public class PlayerDeadState : PlayerState
{
    public PlayerDeadState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (!Ashfall.ChapterSession.Active) GameObject.Find("Canvas").GetComponent<UI>().SwitchOnEndScene();
    }

    public override void Update()
    {
        base.Update();
        player.SetZeroVelocity();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
