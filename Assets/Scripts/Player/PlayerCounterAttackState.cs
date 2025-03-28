using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    private bool canCreateClone;
    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
        : base(_player, _stateMachine, _animBoolName)
    {
    }
    
    public override void Enter()
    {
        base.Enter();
        canCreateClone = true;
        stateTimer = player.counterAttackDuration;
        player.anim.SetBool("SuccessfulCounterAttack", false);
        
    }

    public override void Update()
    {
        base.Update();
        player.SetZeroVelocity();
        Collider2D[] detectedObjects = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);
        foreach (var detectedObject in detectedObjects) {

            if (detectedObject.TryGetComponent(out Arrow_Controller arrow_Controller)) {
                arrow_Controller.FlipArrow();
                SuccessfulCounterAttack();
            }
            
            if (detectedObject.TryGetComponent(out Enemy enemy)) {
                if (enemy.CanBeStunned())
                {
                    SuccessfulCounterAttack();

                    player.skillManager.parry.UseSkill(); // going to use to restore health on parry.

                    if (canCreateClone)
                    {
                        canCreateClone = false;
                        player.skillManager.parry.MakeMirageOnParry(detectedObject.transform);
                    }
                }
            }
        }

        if (stateTimer < 0 || triggeredCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    private void SuccessfulCounterAttack()
    {
        stateTimer = 10; // any value bigger than 1
        player.anim.SetBool("SuccessfulCounterAttack", true);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
