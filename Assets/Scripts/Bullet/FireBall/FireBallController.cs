using UnityEngine;
using UnityEngine.TextCore.Text;
public class FireBallController : MonoBehaviour
{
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
            var target = other.GetComponent<CharacterStats>();
            if (target != null)
            {
                // Kiểm tra xem đối tượng đã có IgniteEffect chưa
                ApplyIgniteEffect(target);
                // Gọi hàm ApplyIgniteEffect để áp dụng IgniteEffect lên đối tượng
            }
            fireballPool.Return(gameObject, 0);
        }
    }

    private void ApplyIgniteEffect(CharacterStats target)
    {
        var statusHandler = target.GetComponent<StatusHandler>();
        if (statusHandler != null)
        {
            // Áp dụng IgniteEffect lên đối tượng với duration và tickInterval riêng
            statusHandler.ApplyAilment(igniteEffect);
        }
    }
}
