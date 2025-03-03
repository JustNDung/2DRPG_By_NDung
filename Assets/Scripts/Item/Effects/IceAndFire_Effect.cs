using UnityEngine;

[CreateAssetMenu(fileName = "Ice and Fire Effect", menuName = "Data/Item effect/Ice and Fire")]
public class IceAndFire_Effect : ItemEffect
{
    [SerializeField] private int comboCounter = 2;
    [SerializeField] private GameObject iceAndFirePrefab;
    [SerializeField] private float xVelocity;
    [SerializeField] private float destroyAfter = 10f;

    public override void ExecuteEffect(Transform respawnPosition)
    {
        Player player = PlayerManager.instance.player;

        bool thirdAttack = player.GetComponent<Player>().primaryAttackState.comboCounter == comboCounter;
        Debug.Log(thirdAttack);
        
        if (thirdAttack) {
            GameObject newIceAndFire = Instantiate(iceAndFirePrefab, respawnPosition.position, player.transform.rotation);

            if (newIceAndFire.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb)) {
                rb.linearVelocity = new Vector2(xVelocity * player.facingDirection, 0);
            }

            Destroy(newIceAndFire, destroyAfter);
        }
    
    }
}
