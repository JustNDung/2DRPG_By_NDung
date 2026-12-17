using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) 
    : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (!player.IsGroundedDetected()) {
            player.LeftLedge();
            stateMachine.ChangeState(player.airState);
            return;
        }
        if (player.ConsumeJump()) {
            stateMachine.ChangeState(player.jumpState);
            return;
        }
        if (Input.GetKeyDown(KeyCode.R) && player.skillManager.blackHole.blackHoleUnlocked)
        {
            if (player.skillManager.blackHole.cooldownTimer > 0) {
                player.playerFX.CreatePopUpText("Cooldown");
                return;
            }
            stateMachine.ChangeState(player.blackHoleState);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Mouse1) && player.skillManager.sword.swordUnlocked)
        {
            if (HasNoSword() && player.skillManager.sword.CanUseSkill())
                stateMachine.ChangeState(player.aimSwordState);
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.Q) && player.skillManager.parry.parryUnlocked)
        {
            if (player.skillManager.parry.CanUseSkill())
                stateMachine.ChangeState(player.counterAttackState);
            return;
        }

        if (player.ConsumeAttack()) {
            stateMachine.ChangeState(player.primaryAttackState);
        }
    }

    private bool HasNoSword()
    {
        if (!player.sword)
        {
            return true;
        }
        player.sword.GetComponent<Sword_Skill_Controller>().ReturnSword();
        return false;
    }

    public override void Exit()
    {
        base.Exit();
    } 
    // Sử dụng GroundedState để chuyển sang các trạng thái khác mà ko cần viết lại code lặp trong hàm Update.
}
