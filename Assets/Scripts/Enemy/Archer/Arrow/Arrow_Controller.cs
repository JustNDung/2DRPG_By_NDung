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
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        arrowCollider = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        if (canMove) {
            rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayerName))
        {
            if (collision.TryGetComponent(out CharacterStats characterStats))
            {
                characterStats.TakeDamage(damage);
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
        GetComponentInChildren<ParticleSystem>().Stop();
        arrowCollider.enabled = false;

        canMove = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        transform.SetParent(collision.transform);

        Destroy(gameObject, Random.Range(5, 7));
    }

    public void FlipArrow() {
        if (flipped) return;
        xVelocity *= -1;
        flipped = true;
        transform.Rotate(0, 180, 0);
        targetLayerName = "Enemy";
    }

}
