using UnityEngine;

public class Bolt : MonoBehaviour
{
    [SerializeField] private float damage = 10f; // Sát thương của Fireball
    private AilmentApplier ailmentApplier;
    private Rigidbody2D rb;
    [SerializeField] private float speed;
    private Vector2 direction;
    private CharacterStats stats;
    [SerializeField] private float boltLifeTime = 5f; // Thời gian sống của Fireball

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ailmentApplier = GetComponent<AilmentApplier>(); // Lấy AilmentApplier từ GameObject
        
        if (ailmentApplier == null)
        {
            Debug.LogError("AilmentApplier not found on Bolt.");
        }
    }

    public void SetupBolt(Vector3 fireballPos, Vector2 direction, CharacterStats stats)
    {
        this.direction = direction; // Lưu hướng bắn
        this.stats = stats; // Lưu thông tin của nhân vật bắn 

        transform.position = fireballPos; // Đặt vị trí 
        Rotate(); // Quay Fireball theo hướng bắn
        PoolManager.Instance.Return("BoltPool", gameObject, boltLifeTime);
    }

    private void Rotate()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180; // Tính toán góc quay
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle)); // Đặt góc quay cho Fireball
    }

    private void Update()
    {
        rb.linearVelocity = direction * speed; // Cập nhật vận tốc của Fireball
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
            PoolManager.Instance.Return("BoltPool", gameObject, 0);
        }
    }
}
