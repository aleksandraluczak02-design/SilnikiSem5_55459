using TMPro;
using UnityEngine;

public class UI_StatisticPanel : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI coinText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
        private void Awake()
    {
        GameSession gameSession = GameSession.Instance;
        PlayerHealth playerHealth = gameSession.player.GetComponent<PlayerHealth>();
        PlayerCoins playerCoins = gameSession.player.GetComponent<PlayerCoins>();

        playerHealth.OnAddHealth += PlayerHealth_OnAddHealth;
        playerHealth.OnHealthInnit += PlayerHealth_OnHealthInnit;
        playerCoins.OnAddCoin += PlayerCoins_OnAddCoin;
        playerCoins.OnCoinInnit += PlayerCoins_OnCoinInnit;

    }

    private void PlayerHealth_OnHealthInnit(int health)
    {
        ModifyHealthText(health);
    }

    private void PlayerHealth_OnAddHealth(int health)
    {
        ModifyHealthText(health);
    }

    private void ModifyHealthText(int obj)
    {
        healthText.text = "Health: " + obj.ToString();
    }

    private void PlayerCoins_OnAddCoin(int coin)
    {
        ModifyCoinText(coin);
    }

    private void PlayerCoins_OnCoinInnit(int coin)
    {
        ModifyCoinText(coin);
    }

    private void ModifyCoinText(int obj)
    {
        coinText.text = "Coins: " + obj.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
