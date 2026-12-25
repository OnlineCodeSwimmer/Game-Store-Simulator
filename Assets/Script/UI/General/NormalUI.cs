using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NormalUI : MonoBehaviour
{
    public enum HUDType
    {
        Money,
        CheckoutPrice,
        Reputation,
        StoreTime,
        StoreDay
    }

    public HUDType type;

    //Base Component
    private TMP_Text text;
    private Image image;
    private Color originalColor;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        image = GetComponent<Image>();

        if (type == HUDType.Money)
        {
            originalColor = text.color;
        }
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
                text.color = playerController.money < 0 ? Color.red : originalColor;
                break;

            case HUDType.CheckoutPrice:
                Checkout checkout = GameManager.instance.checkOut;

                text.text = string.Format("${0:F2}", checkout.totalPrice);
                break;

            case HUDType.Reputation:
                text.text = string.Format("{0}", TaskManager.instance.reputation);
                break;

            case HUDType.StoreTime:
                int minutes = TimeManager.instance.currentMinutes;
                text.text = string.Format("{0:00}:{1:00}", minutes / 60, minutes % 60);
                break;

            case HUDType.StoreDay:
                text.text = string.Format("Day {0}", TimeManager.instance.currentDay);
                break;
        }
    }
}
