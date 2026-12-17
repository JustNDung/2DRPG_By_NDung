using UnityEngine;

public class FireBallController : MonoBehaviour
{
    [SerializeField] private float damage = 10f; // Sát thương của Fireball
    private AilmentApplier ailmentApplier;
    private Rigidbody2D rb;
    private float xVelocity;
    private CharacterStats stats;
    [SerializeField] private float fireBallLifeTime = 5f; // Thời gian sống của Fireball

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ailmentApplier = GetComponent<AilmentApplier>(); // Lấy AilmentApplier từ GameObject
        
        if (ailmentApplier == null)
        {
            Debug.LogError("AilmentApplier not found on FireballController.");
        }
    }

    public void SetupFireball(Vector3 fireballPos, float xVelocity, CharacterStats stats)
    {
        this.stats = stats;
        this.xVelocity = xVelocity; // Lưu xVelocity vào biến


        transform.position = fireballPos; // Đặt vị trí của Fireball
        PoolManager.Instance.Return("FireballPool", gameObject, fireBallLifeTime);
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y); // Cập nhật vận tốc của Fireball
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            if (other.TryGetComponent(out PlayerStats target) && !target.isDead && !target.isInvincible)
            {
                if (stats) stats.DoDamage(target);
                else target.TakeDamage(damage);
                if (ailmentApplier && !target.isDead) ailmentApplier.ApplyTo(target.gameObject);
            }
            PoolManager.Instance.Return("FireballPool", gameObject, 0);
        }
    }
}
