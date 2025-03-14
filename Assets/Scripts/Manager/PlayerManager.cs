using UnityEngine;

public class PlayerManager : MonoBehaviour, ISaveManager
{
    public static PlayerManager instance;
    public Player player;
    public int currency;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HaveEnoughMoney(int price) {
        if (price > currency) {
            Debug.Log("Not enough money");
            return false;
        }
        currency -= price;
        return true;
    }

    public int CurrentCurrencyAmount() => currency;

    public void LoadData(GameData gameData)
    {
        this.currency = gameData.currency;
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.currency = this.currency;
    }
}
