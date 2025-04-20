using UnityEngine;

public class SmallFireTorch : MonoBehaviour
{
    [SerializeField] private float minThunderSplashCooldown;
    [SerializeField] private float maxThunderSplashCooldown;
    [SerializeField] private GameObject sourceDamage;
    private CharacterStats stats; // Tham chiếu đến CharacterStats
    private float thunderSplashCooldownTimer;

    private void Start()
    {
        stats = sourceDamage.GetComponent<CharacterStats>(); // Lấy thông tin của nhân vật bắn
        thunderSplashCooldownTimer = Random.Range(minThunderSplashCooldown, maxThunderSplashCooldown);
        if (stats == null)
        {
            Debug.LogError("CharacterStats not found on sourceDamage GameObject.");
        }
    }

    private void Update()
    {
        thunderSplashCooldownTimer -= Time.deltaTime;
    }


    private void SpawnThunderSplash(Vector3 position) {
        GameObject thunderSplash = PoolManager.Instance.Get("ThunderSplashPool"); // Get a bolt from the pool
        if (thunderSplash != null)
        {
            if (thunderSplash.TryGetComponent<ThunderSplash>(out ThunderSplash thunderSplashComponent))
            {
                thunderSplashComponent.SetupThunderSplash(position, stats); // Setup the bolt with position and velocity
            }
            else
            {
                Debug.LogError("Bolt component not found on the bolt GameObject.");
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player) && thunderSplashCooldownTimer <= 0)
        {
            if (player.IsGroundedDetected()) {
                thunderSplashCooldownTimer = Random.Range(minThunderSplashCooldown, maxThunderSplashCooldown);
                SpawnThunderSplash(transform.position + new Vector3(0, 1f, 0)); // Spawn the thunder splash at the torch position
            }
        }
    }




}
