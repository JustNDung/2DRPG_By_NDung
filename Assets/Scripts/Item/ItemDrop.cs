using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private GameObject dropPrefab;

    public void DropItem()
    {
        GameObject drop = Instantiate(dropPrefab, transform.position, Quaternion.identity);
        Vector2 randomVelocity = new Vector2(Random.Range(-5f, 5f), Random.Range(15f, 20f));
        drop.GetComponent<ItemObject>().SetupItem(itemData, randomVelocity);
    }
}
