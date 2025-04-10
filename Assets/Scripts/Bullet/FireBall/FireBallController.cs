using UnityEngine;

public class FireBallController : MonoBehaviour
{
    [SerializeField] private float damage = 10f; // Sát thương của Fireball
    private AilmentApplier ailmentApplier;
    private IgniteEffect igniteEffect;  // ScriptableObject của IgniteEffect
    private Rigidbody2D rb;
    private Animator anim;
    private float xVelocity;
    private GameObjectPooling fireballPool; // Pooling cho Fireball
    [SerializeField] private float fireBallLifeTime = 5f; // Thời gian sống của Fireball

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ailmentApplier = GetComponent<AilmentApplier>(); // Lấy AilmentApplier từ GameObject
        
        if (ailmentApplier == null)
        {
            Debug.LogError("AilmentApplier not found on FireballController.");
        }
    }

    public void SetupFireball(IgniteEffect igniteEffect, Vector3 fireballPos, GameObjectPooling fireballPool, float xVelocity)
    {
        this.igniteEffect = igniteEffect; // Lưu IgniteEffect vào biến
        this.fireballPool = fireballPool; // Lưu GameObjectPooling vào biến
        this.xVelocity = xVelocity; // Lưu xVelocity vào biến

        transform.position = fireballPos; // Đặt vị trí của Fireball
        fireballPool.Return(gameObject, fireBallLifeTime);
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(xVelocity, rb.linearVelocity.y); // Cập nhật vận tốc của Fireball
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            other.gameObject.GetComponent<CharacterStats>()?.TakeDamage(damage);
            ailmentApplier.ApplyTo(other.gameObject);
            fireballPool.Return(gameObject, 0);
        }
    }
}
