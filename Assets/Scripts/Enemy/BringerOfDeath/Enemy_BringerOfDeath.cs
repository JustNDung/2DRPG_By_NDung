using Unity.VisualScripting;
using UnityEngine;

public class Enemy_BringerOfDeath : Enemy
{
    public bool bostFightBegun;
    [Header("Teleport details")]
    [SerializeField] private BoxCollider2D arena;
    [SerializeField] private Vector2 surroundingCheckSize;
    public float chanceToTeleport;
    public float defaultChanceToTeleport = 25;
    public float increaseChanceToTeleport = 5;
    [Header("Spell cast details")]
    [SerializeField] private GameObject spellPrefab;
    [SerializeField] private Vector2 spellOffset;
    public int amountOfSpells;
    public float spellCooldown;
    public float lastTimeCast;
    [SerializeField] private float spellStateCooldown;
    #region States
    public BringerOfDeathAttackState attackState { get; private set; }
    public BringerOfDeathBattleState battleState { get; private set; }
    public BringerOfDeathDeadState deadState { get; private set; }
    public BringerOfDeathIdleState idleState { get; private set; }
    public BringerOfDeathSpellCastState spellCastState { get; private set; }
    public BringerOfDeathTeleportState teleportState { get; private set; }

    [SerializeField] private string attack = "Attack";
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string teleport = "Teleport";
    [SerializeField] private string spellCast = "SpellCast";
    [SerializeField] private string move = "Move";

    #endregion

    protected override void Awake()
    {
        base.Awake();
        SetupDefaultFacingDirection(-1);
        attackState = new BringerOfDeathAttackState(stateMachine, this, attack, this);
        battleState = new BringerOfDeathBattleState(stateMachine, this, move, this);
        deadState = new BringerOfDeathDeadState(stateMachine, this, idle, this);
        idleState = new BringerOfDeathIdleState(stateMachine, this, idle, this);
        spellCastState = new BringerOfDeathSpellCastState(stateMachine, this, spellCast, this);
        teleportState = new BringerOfDeathTeleportState(stateMachine, this, teleport, this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    public void CastSpell() {
        Player player = PlayerManager.instance.player;

        float xOffset = 0;

        if (player.rb.linearVelocity.x != 0) {
            xOffset = player.facingDirection * spellOffset.x;
        }

        Vector3 spellPosition = new Vector3(player.transform.position.x + xOffset, player.transform.position.y + spellOffset.y);

        GameObject newSpell = Instantiate(spellPrefab, spellPosition, Quaternion.identity);
        newSpell.GetComponent<BringerOfDeathSpellController>().SetupSpell(characterStats);
    }

    public void BeginDuel(BoxCollider2D bounds)
    {
        arena = bounds;
        bostFightBegun = true;
    }

    public void FindPosition() {
        if (!arena) return;
        var previous = transform.position;
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = Random.Range(arena.bounds.min.x + 3, arena.bounds.max.x - 3);
            var hit = Physics2D.Raycast(new Vector2(x, arena.bounds.max.y), Vector2.down, 100, whatIsGround);
            if (!hit) continue;
            transform.position = new Vector3(x, hit.point.y + cd.bounds.extents.y + .08f);
            if (!SomethingIsAround()) return;
        }
        transform.position = previous;
    }

    private RaycastHit2D GroundBelowCheck() 
    => Physics2D.Raycast(transform.position, Vector2.down, 100, whatIsGround);
    private bool SomethingIsAround() 
    => Physics2D.BoxCast(transform.position, surroundingCheckSize, 0, Vector2.zero, 0, whatIsGround);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.DrawLine(transform.position
        , new Vector3(transform.position.x, transform.position.y - GroundBelowCheck().distance)
        );

        Gizmos.DrawWireCube(transform.position, surroundingCheckSize);

    }

    public bool CanTeleport() {
        if (Random.Range(0, 100) <= chanceToTeleport) {
            chanceToTeleport = defaultChanceToTeleport;
            return true;
        }
        return false;
    }

    public bool CanDoSpellCast() {
        if (Time.time >= lastTimeCast + spellStateCooldown) {
            return true;
        }

        return false;
    }
}
