using UnityEngine;

public class BODFightArena : MonoBehaviour
{
    
    public GameObject bodBoss;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            bodBoss.GetComponent<Enemy_BringerOfDeath>().bostFightBegun = true;
        }
    }
}
