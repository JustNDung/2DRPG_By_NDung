using UnityEngine;

public class SmallBlueTorch : MonoBehaviour
{
    [SerializeField] private GameObject sourceDamage;
    [SerializeField] private float minBoltCooldown;
    [SerializeField] private float maxBoltCooldown;
    private float boltCooldownTimer;
    private Player player;
    private CharacterStats stats;

    private void Start()
    {
        player = PlayerManager.instance.player;   
        stats = sourceDamage.GetComponent<CharacterStats>();
        boltCooldownTimer = Random.Range(minBoltCooldown, maxBoltCooldown); // Initialize the cooldown timer
    }

    private void Update()
    {
        boltCooldownTimer -= Time.deltaTime;

        if (boltCooldownTimer <= 0f)
        {
            boltCooldownTimer = Random.Range(minBoltCooldown, maxBoltCooldown); // Reset the cooldown timer
            // Do something here, like shooting a bolt or activating the torch
            ShootBolt();
        }   
    }

    private void ShootBolt()
    {
        GameObject bolt = PoolManager.Instance.Get("BoltPool"); // Get a bolt from the pool
        if (bolt != null)
        {
            if (bolt.TryGetComponent<Bolt>(out Bolt boltComponent))
            {
                Vector2 shootingDirection = GetBoltShootingDirection(); // Get the shooting direction
                boltComponent.SetupBolt(transform.position, shootingDirection, stats); // Setup the bolt with position and velocity
            }
            else
            {
                Debug.LogError("Bolt component not found on the bolt GameObject.");
            }
        }
    }

    private Vector2 GetBoltShootingDirection()
    {
        Vector2 direction = player.transform.position - transform.position;
        direction.Normalize(); // Normalize the direction vector to get a unit vector
        return direction; // Return the normalized direction vector
    }


}
