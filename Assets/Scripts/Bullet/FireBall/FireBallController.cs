
using UnityEngine;

public class FireBallController : MonoBehaviour
{
    [SerializeField] private float fireBallLifeTime;
    private Rigidbody2D rb;
    private Animator anim;
    private float xVelocity;
    private CharacterStats myStats;
    private GameObjectPooling fireBallPool;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public void SetupFireBall(CharacterStats myStats ,Vector3 fireBallPos
    , GameObjectPooling fireBallPool, float xVelocity) {

        this.fireBallPool = fireBallPool;
        this.myStats = myStats;
        transform.position = fireBallPos;
        this.xVelocity = xVelocity;

        fireBallPool.Return(gameObject, fireBallLifeTime);

    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) {
            if (myStats.GetComponent<IDamageDealer>() != null)
            {
                myStats.DoDamage(collision.gameObject.GetComponent<CharacterStats>());
            }
            fireBallPool.Return(gameObject, 0);
        }
    }
}
