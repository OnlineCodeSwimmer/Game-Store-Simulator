using UnityEngine;

[CreateAssetMenu(fileName = "StockData", menuName = "Scriptable Objects/StockData")]
public class StockData : ScriptableObject
{
    public enum StockType
    {
        GameCartridge,
        GameConsole,
        GamingGiftCard,
        GamingMerchandise,
        GamingEquipment


    }

    public string stockId;
    public string stockName;
    public StockType stockType;
    public GameObject prefab;
    public float purchasePrice;    
    public float defaultSellPrice;
    public Sprite productIcon;
}
