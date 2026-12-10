using TMPro;
using UnityEngine;

public class PlayerEconomySystem : MonoBehaviour
{
    [SerializeField] private int startingCoin = 50;
    [SerializeField] private TMP_Text coinText; 
    private int currentEconomy = 0;
    //private int coins = 50 ;

    private void Start() {
        currentEconomy = startingCoin;
        UpdateCoins();
    }

    public void AddCoins(int amount) {
        currentEconomy += amount;
        Debug.Log("Total Coins:"+currentEconomy);
        UpdateCoins();
    }

    public bool TrySpend(int amount) {
        
        if (amount <= currentEconomy) {
            currentEconomy -= amount;
            Debug.Log("Total Coins:" + currentEconomy);
            UpdateCoins();
            return true;
        }

        Debug.Log("Not Enough Coins:" + currentEconomy);
        return false;
            
    }

    private void UpdateCoins() {
        coinText.text = "Coins: " + currentEconomy.ToString();
    }

}
