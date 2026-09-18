using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NormalUI : MonoBehaviour
{
    public enum HUDType
    {
        Money,
        CheckoutPrice
    }

    public HUDType type;

    //Base Component
    private TMP_Text text;
    private Image image;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        image = GetComponent<Image>();
    }

    private void Update()
    {
        Display();
    }

    private void Display()
    {
        switch (type)
        {
            case HUDType.Money:
                PlayerController playerController= GameManager.instance.playerController;

                text.text = string.Format("${0:F2}", playerController.money);
                break;

            case HUDType.CheckoutPrice:
                Checkout checkout = GameManager.instance.checkOut;

                text.text = string.Format("${0:F2}", checkout.totalPrice);
                break;
        }
    }
}
