using UnityEngine;

public class Arrow_Controller : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float xVelocity;
    [SerializeField] private string targetLayerName = "Player";
    [SerializeField] private bool worked;
    [SerializeField] private bool flipped;
    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayerName))
        {
            if (collision.TryGetComponent(out CharacterStats characterStats)) {
                characterStats.TakeDamage(damage);
            }
        }   
    }

    public void FlipArrow() {
        if (flipped) return;
        xVelocity *= -1;
        flipped = true;
        transform.Rotate(0, 180, 0);
        targetLayerName = "Enemy";
    }

}
