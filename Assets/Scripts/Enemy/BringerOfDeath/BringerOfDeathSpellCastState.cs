using UnityEngine;

public class BringerOfDeathSpellCastState : EnemyState
{
    private Enemy_BringerOfDeath enemyBOD;

    private int amountOfSpells;
    private float spellTimer;

    public BringerOfDeathSpellCastState(EnemyStateMachine stateMachine, Enemy enemy, string animBoolName, Enemy_BringerOfDeath enemyBOD) 
    : base(stateMachine, enemy, animBoolName)
    {
        this.enemyBOD = enemyBOD;
    }

    public override void Enter() {
        base.Enter();

        amountOfSpells = enemyBOD.amountOfSpells;
        spellTimer = .5f;
    }

    public override void Update()
    {
        base.Update();

        spellTimer -= Time.deltaTime;

        if (CanCast()) {
            enemyBOD.CastSpell();
        }
        

        if (amountOfSpells <= 0) {
            stateMachine.ChangeState(enemyBOD.teleportState);
        }
    }

    public override void Exit() {
        base.Exit();
        enemyBOD.lastTimeCast = Time.time;
    }

    private bool CanCast() {
        if (amountOfSpells > 0 && spellTimer < 0) {
            amountOfSpells--;
            spellTimer = enemyBOD.spellCooldown;
            return true;
        }

        return false;
    }
}
