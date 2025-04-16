using System;
using UnityEngine;

public class EDWAttackState : EnemyState
{
    [SerializeField] private String comboCounterStr = "ComboCounter";
    public int comboCounter { get; private set; }
    private float lastTimeAttacked;
    [SerializeField] private float comboWindow = 2;
    private Transform player;
    private Enemy_EvilDarkWizard enemyEDW;
    public EDWAttackState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_EvilDarkWizard enemyEDW) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyEDW = enemyEDW;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;

        if (comboCounter > 1 || Time.time > lastTimeAttacked + comboWindow) {
            comboCounter = 0;
        }
        enemyEDW.anim.SetInteger(comboCounterStr, comboCounter);

        //float attackDir = enemyEDW.facingDirection;
        //enemyEDW.SetVelocity(enemyEDW.attackMovement[comboCounter].x * attackDir, enemyEDW.attackMovement[comboCounter].y);
    }
    public override void Update()
    {
        base.Update();

        if (player.TryGetComponent(out PlayerStats playerStats)) {
            if (playerStats.isDead) {
                stateMachine.ChangeState(enemyEDW.idleState);
            }
        }

        if (triggerCalled) {
            stateMachine.ChangeState(enemyEDW.idleState);
        }

        enemyEDW.SetZeroVelocity();
        
    }

    public override void Exit()
    {
        base.Exit();

        lastTimeAttacked = Time.time;
        //enemyEDW.StartCoroutine("BusyFor", 0.2f);
        comboCounter++;
    }
}
