using System;
using UnityEngine;

public class EDWAttackState : EnemyState
{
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

        if (enemyEDW.comboCounter > 1 || Time.time > enemyEDW.lastTimeAttacked + enemyEDW.comboWindow) {
            enemyEDW.comboCounter = 0;
        }
        enemyEDW.anim.SetInteger(enemyEDW.comboCounterStr, enemyEDW.comboCounter);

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

        enemyEDW.lastTimeAttacked = Time.time;
        //enemyEDW.StartCoroutine("BusyFor", 0.2f);
        enemyEDW.comboCounter++;
    }
}
