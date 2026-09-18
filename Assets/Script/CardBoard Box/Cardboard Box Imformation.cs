using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardboardBoxImformation : MonoBehaviour
{
    public Image stockImage;
    public TMP_Text stockAmoutText;


    private void Awake()
    {
        stockImage = transform.Find("Image").GetComponent<Image>();
        stockAmoutText = transform.Find("Text (TMP)").GetComponent <TMP_Text>();
    }
    private void Update()
    {
        Towards();
    }

    private void Towards()
    {
        PlayerController playerController = GameManager.instance.playerController.GetComponent<PlayerController>();

        Vector3 dirction = playerController.playerCamera.transform.position - transform.position;
        dirction.y = 0;
        transform.forward = - dirction.normalized;
        

    }



    public void Show(StockData stockData, int stockAmout,Vector3 targetPosition)
    {
        transform.position= targetPosition;
        stockImage.sprite = stockData.productIcon;
        stockAmoutText.text = string.Format("{0}", stockAmout);
        gameObject.SetActive(true);
    }

    public void Show(FacilityData facilityData, int facilityAmout, Vector3 targetPosition)
    {
        transform.position = targetPosition;
        stockImage.sprite = facilityData.facilityIcon;
        stockAmoutText.text = string.Format("{0}", facilityAmout);
        gameObject.SetActive(true);
    }


}
