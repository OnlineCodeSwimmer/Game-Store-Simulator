using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComputerShopPurchase : MonoBehaviour
{
    //UI
    [Header("UI")]
    public TMP_Text totalPriceText;

    //Spwan Point
    [Header("Spawn Point")]
    public SpawnCardboardBoxPoint boxSpawnPoint;
    public Button confirmPurchaseButton;

    //Purchase Items
    private ComputerShopPurchaseItem[] purchaseItems;

    //Summary
    private float totalPrice;


    private void OnEnable()
    {
        SubscribeEvents();
        RefreshShop();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    //Refresh Related
    private void RefreshShop()
    {
        purchaseItems = GetComponentsInChildren<ComputerShopPurchaseItem>(true);

        for (int i = 0; i < purchaseItems.Length; i++)
        {
            purchaseItems[i].RefreshReputationUI();
        }

        RefreshTotalPrice();
    }



    public void RefreshTotalPrice()
    {
        purchaseItems = GetComponentsInChildren <ComputerShopPurchaseItem>(true);

        totalPrice = 0f;

        for (int i = 0; i < purchaseItems.Length; i++)
        {
            totalPrice += purchaseItems[i].CalculatePurchasePrice();
        }

        totalPriceText.text = string.Format("${0:F2}",totalPrice );

        RefreshConfirmButton();
    }

    private void RefreshConfirmButton()
    {
        PlayerController player = GameManager.instance.playerController;
        confirmPurchaseButton.interactable = totalPrice > 0f && player.money >= totalPrice;
    }


    //Confirm Button Event
    public void ConfirmPurchase()
    {
        RefreshShop();

        if (totalPrice <= 0f) return;
        
        PlayerController player = GameManager.instance.playerController;

        if (player.money < totalPrice) return;
       

        player.money -= totalPrice;

        
        for (int i = 0; i < purchaseItems.Length; i++)
        {
            purchaseItems[i].SpawnPurchasedBoxes(boxSpawnPoint);
        }

        RefreshTotalPrice();
    }



    //SubscribeEvents & UnsubscribeEvents
    private void SubscribeEvents()
    {
        TaskManager.ReputationChanged += RefreshShop;
    }

    private void UnsubscribeEvents()
    {
        TaskManager.ReputationChanged -= RefreshShop;
    }
}


