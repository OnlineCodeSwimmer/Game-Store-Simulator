using TMPro;
using UnityEngine;

public class ComputerShopPurchaseItem: MonoBehaviour
{
    //Enum
    //Purchase Item Type
    public enum PurchaseItemType
    {
        Stock,
        Facility
    }

    [Header("Item Type")]
    public PurchaseItemType itemType;

    //Item Data
    [Header("Stock Data")]
    public StockData stockData;

    [Header("Facility Data")]
    public FacilityData facilityData;

    //Prefab
    public GameObject boxPrefab;


    //UI
    [Header("UI")]
    public TMP_Text amountText;

    //Purchase Varible
    private int selectedBoxAmount;

    //Component
    private ComputerShopPurchase purchaseUI;

    private void Awake()
    {
        purchaseUI = GetComponentInParent<ComputerShopPurchase>();
    }

    //Add and Minus Button Event
    public void IncreaseAmount()
    {
        selectedBoxAmount++;

        RefreshAmountText();

        purchaseUI.RefreshTotalPrice();
    }


    public void DecreaseAmount()
    {
        if (selectedBoxAmount <= 0)
        {
            return;
        }

        selectedBoxAmount--;

        RefreshAmountText();

        purchaseUI.RefreshTotalPrice();
    }


    private void RefreshAmountText()
    {
        int itemAmount = CalculateItemAmount();
        amountText.text = itemAmount.ToString();
    }



    //Calulate Purchase Price and Amount for refresh shop interface information
    public float CalculatePurchasePrice()
    {
        int itemAmount = CalculateItemAmount();

        switch (itemType)
        {
            case PurchaseItemType.Stock:

                return stockData.purchasePrice *
                       itemAmount;


            case PurchaseItemType.Facility:

                return facilityData.purchasePrice *
                       itemAmount;
        }

        return 0f;
    }
    private int CalculateItemAmount()
    {
        switch (itemType)
        {
            case PurchaseItemType.Stock:

                StockCardboardBox stockBox = boxPrefab.GetComponent<StockCardboardBox>();
                return selectedBoxAmount *stockBox.Amount;


            case PurchaseItemType.Facility:
                return selectedBoxAmount;
        }
        return 0;
    }

    //Spawn Area
    public void SpawnPurchasedBoxes(SpawnCardboardBoxPoint boxSpawnPoint)
    {
        for (int i = 0; i < selectedBoxAmount; i++)
        {
            switch (itemType)
            {
                case PurchaseItemType.Stock:
                    boxSpawnPoint.SpawnStockBox(boxPrefab,stockData);
                    break;

                case PurchaseItemType.Facility:
                    boxSpawnPoint.SpawnFacilityBox(boxPrefab,facilityData);
                    break;
            }
        }

        selectedBoxAmount = 0;

        RefreshAmountText();
    }
}


