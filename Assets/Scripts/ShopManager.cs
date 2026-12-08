using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("Gia mua Gold bang Diamond")]
    public int priceGold1000 = 50;
    public int priceGold10000 = 500;
    public int priceGold100000 = 5000;

    public void BuyGold1000()
    {
        BuyGold(1000, priceGold1000);
    }

    public void BuyGold10000()
    {
        BuyGold(10000, priceGold10000);
    }

    public void BuyGold100000()
    {
        BuyGold(100000, priceGold100000);
    }

    private void BuyGold(int goldAmount, int diamondPrice)
    {
        if (PlayerStats.Instance.diamond < diamondPrice)
        {
            return;
        }

        PlayerStats.Instance.diamond -= diamondPrice;
        PlayerStats.Instance.addGold(goldAmount);
        PlayerStats.Instance.SaveData();
    }
}