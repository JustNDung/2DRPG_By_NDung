using System;
using UnityEngine;

public class PlayerPrimaryAttackState : PlayerState
{
    [SerializeField] private String comboCounterStr = "ComboCounter";
    public int comboCounter { get; private set; }
    private float lastTimeAttacked;
    [SerializeField] private float comboWindow = 2;
    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
    : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // AudioManager.instance.PlaySFX(2);
        xInput = Input.GetAxisRaw("Horizontal");
        if (comboCounter > 2 || Time.time > lastTimeAttacked + comboWindow) {
            comboCounter = 0;
        }
        player.anim.SetInteger(comboCounterStr, comboCounter);

        float attackDir = player.facingDirection;
        if (xInput != 0) {
            attackDir = xInput;
        }
        
        player.SetVelocity(player.attackMovement[comboCounter].x * attackDir, player.attackMovement[comboCounter].y);
        stateTimer = 0.1f;
    }
    public override void Update()
    {   
        base.Update();

        if (stateTimer < 0) {
            player.SetZeroVelocity();
        }

        if (triggeredCalled || stateTimer < -1.6f) {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine(player.BusyFor(.055f));
        comboCounter++;
        lastTimeAttacked = Time.time;
    }

}
