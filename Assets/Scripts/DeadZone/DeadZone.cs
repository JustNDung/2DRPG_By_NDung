using UnityEngine;
using UnityEngine.TextCore.Text;

public class DeadZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out CharacterStats characterStats))    
        {
            characterStats.KillEntity();
        } 
        else 
        {
            Destroy(collision.gameObject);
        }
    }
}
