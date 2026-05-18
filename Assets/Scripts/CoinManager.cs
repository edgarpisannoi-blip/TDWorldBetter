using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    public int coins;
    public TextMeshProUGUI coinTxt;

    [SerializeField] private int maxCoins = 100;

    private void Awake()
    {
        instance = this;
        UpdateCoins(0);
    }

    public void UpdateCoins(int changeAmount)
    {
        coins += changeAmount;

        coins = Mathf.Clamp(coins, 0, maxCoins);

        coinTxt.text = coins.ToString();
    }
}