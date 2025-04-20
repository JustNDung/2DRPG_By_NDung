using UnityEngine;

public enum SlimeType
{
    Big,
    Medium,
    Small
}
public class Enemy_Slime : Enemy
{
    [Header("Slime specific")]
    [SerializeField] private SlimeType slimeType;
    [SerializeField] private int slimeToCreate;
    [SerializeField] private GameObject slimePrefab;
    private ObjectPool slimePool;
    [SerializeField] private int slimePoolSize;
    private Transform slimeParent;
    [SerializeField] private Vector2 minCreationVelocity;
    [SerializeField] private Vector2 maxCreationVelocity;
    #region States
    public SlimeIdleState idleState { get; private set; }
    public SlimeMoveState moveState { get; private set; }
    public SlimeAttackState attackState { get; private set; }
    public SlimeDeadState deadState { get; private set; }
    public SlimeStunnedState stunnedState { get; private set; }
    public SlimeBattleState battleState { get; private set; }
    [SerializeField] private string idle = "Idle";
    [SerializeField] private string move = "Move";
    [SerializeField] private string attack = "Attack";
    [SerializeField] private string stunned = "Stunned";
    #endregion  

    protected override void Awake() {
        base.Awake();
        SetupDefaultFacingDirection(-1);

        idleState = new SlimeIdleState(stateMachine, this, idle, this);
        moveState = new SlimeMoveState(stateMachine, this, move, this);
        attackState = new SlimeAttackState(stateMachine, this, attack, this);
        stunnedState = new SlimeStunnedState(stateMachine, this, stunned, this);
        battleState = new SlimeBattleState(stateMachine, this, move, this);
        deadState = new SlimeDeadState(stateMachine, this, idle, this);
        
        if (slimeType == SlimeType.Small) {
            return;
        }

        slimeParent = new GameObject(slimePrefab.name + "SlimeHolder").transform;
        slimePool = new ObjectPool(slimePrefab, slimePoolSize, slimeParent);
    }
    protected override void Start() {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update() {
        base.Update();
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned()) {
            stateMachine.ChangeState(stunnedState);
            return true;
        }
        return false;
    }
    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
        
        if (slimeType == SlimeType.Small) {
            return;
        }

        slimePool.Return(gameObject, 1);
        CreateSlime(slimeToCreate, slimePrefab);
    }

    private void CreateSlime(int amountOfSlime, GameObject slime) {
        for (int i = 0; i < amountOfSlime; i++) {
            GameObject newSlime = slimePool.Get();
            newSlime.transform.position = transform.position;
            
            if (newSlime.TryGetComponent(out Enemy_Slime slimeScript)) {
                slimeScript.SetupSlime(facingDirection);
            }
        }
    }

    public void SetupSlime(int facingDir) {
        if (facingDir != facingDirection) {
            Invoke(nameof(DelayedFlip), 0.1f);
        }
        float xVelocity = Random.Range(minCreationVelocity.x, maxCreationVelocity.x);
        float yVelocity = Random.Range(minCreationVelocity.y, maxCreationVelocity.y);

        isKnocked = true;

        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(xVelocity * -facingDirection, yVelocity);
        Invoke(nameof(CancelKnockback), 1.5f);
    }

    private void DelayedFlip()
    {
        Flip();
    }

    private void CancelKnockback() {
        isKnocked = false;
    }

    

    
}

