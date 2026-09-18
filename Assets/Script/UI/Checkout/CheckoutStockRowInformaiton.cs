using TMPro;
using UnityEngine;

public class CheckoutStockRowInformaiton : MonoBehaviour
{
    //Text
    public TMP_Text stockNameText;
    public TMP_Text amountText;
    public TMP_Text priceText;



    //Base Information
    private StockData stockData;
    private int amount;



    public void Initialize(StockData data)
    {
        stockData = data;
        amount = 1;

        RefreshDisplay();
    }

    public void IncreaseAmount()
    {
        amount++;
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        stockNameText.text = stockData.stockName;
        amountText.text = string.Format("x{0}",amount);
        priceText.text = string.Format("${0:F2}", stockData.defaultSellPrice * amount);
    }

    public bool IsSameStock(StockData data)
    {
        return stockData == data;
    }

}
