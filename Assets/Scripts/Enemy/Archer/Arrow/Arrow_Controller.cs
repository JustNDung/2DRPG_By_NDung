
using UnityEngine;

public class Arrow_Controller : MonoBehaviour
{
    private CapsuleCollider2D arrowCollider;
    [SerializeField] private float damage;
    [SerializeField] private float xVelocity;
    [SerializeField] private string targetLayerName = "Player";
    [SerializeField] private bool canMove;
    [SerializeField] private bool flipped;
    private Rigidbody2D rb;
    private CharacterStats characterStats;
    private int direction;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        arrowCollider = GetComponent<CapsuleCollider2D>();
    }

    public void SetupArrow(Transform arrowPosition, CharacterStats characterStats, float speed, int direction) {

        transform.SetParent(null);
        transform.SetPositionAndRotation(arrowPosition.position, Quaternion.Euler(0, direction < 0 ? 180 : 0, 0));
        flipped = false;
        GetComponentInChildren<ParticleSystem>()?.Play();
        this.characterStats = characterStats;
        this.direction = direction;

        xVelocity = speed;

        targetLayerName = "Player";
        arrowCollider.enabled = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.linearVelocity = new Vector2(speed * direction, 0);
        canMove = true;
        Invoke(nameof(Expire), 7);

    }

    private void Expire()
    {
        if (canMove) PoolManager.Instance.Return("ArrowPool", gameObject, 0);
    }

    private void Update()
    {
        if (canMove) {
            rb.linearVelocity = new Vector2(xVelocity * direction, rb.linearVelocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canMove) return;
        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayerName))
        {
            if (characterStats && collision.TryGetComponent(out CharacterStats target))
            {
                characterStats.DoDamage(target);
            }
            StuckInto(collision);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            StuckInto(collision);
        }
    }

    private void StuckInto(Collider2D collision)
    {
        CancelInvoke(nameof(Expire));
        GetComponentInChildren<ParticleSystem>()?.Stop();
        arrowCollider.enabled = false;

        canMove = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        transform.SetParent(collision.transform);

        PoolManager.Instance.Return("ArrowPool", gameObject, 1.5f);
    }

    public void FlipArrow() {
        if (flipped) return;
        xVelocity *= -1;
        flipped = true;
        transform.Rotate(0, 180, 0);
        targetLayerName = "Enemy";
    }

}
