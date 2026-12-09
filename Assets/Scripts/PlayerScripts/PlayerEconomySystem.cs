using TMPro;
using UnityEngine;

public class PlayerEconomySystem : MonoBehaviour
{

    [SerializeField] private TMP_Text coinText; 
    private int currentEconomy = 0;
    //private int coins = 50 ;

   public void AddCoins(int amount) {
        currentEconomy += amount;
        Debug.Log("Total Coins:"+currentEconomy);
    }

    public void ReduceCoins(int amount) {
        currentEconomy -= amount;
        Debug.Log("Total Coins:" + currentEconomy);
    }

    public void UpdateCoins() {
        coinText.text = "Coins: " + currentEconomy.ToString();
    }

}
