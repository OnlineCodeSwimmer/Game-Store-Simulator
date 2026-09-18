using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class ShelfLable : MonoBehaviour
{
    private Image stockImage;
    private TMP_Text nameText;
    private TMP_Text priceText;


    private void Awake()
    {
        stockImage=transform.Find("Shelf Lable UI/StockImage").GetComponent<Image>();
        nameText = transform.Find("Shelf Lable UI/Name").GetComponent<TMP_Text>();
        priceText= transform.Find("Shelf Lable UI/Price").GetComponent<TMP_Text>();
    }
    private void Start()
    {
        gameObject.SetActive(false);

    }

    public void Show(StockData stockBasicData)
    {
        stockImage.sprite = stockBasicData.productIcon;
        nameText.text = string.Format("{0}", stockBasicData.stockName);
        priceText.text = string.Format("${0:F2}", stockBasicData.defaultSellPrice);
        gameObject.SetActive(true);

    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
