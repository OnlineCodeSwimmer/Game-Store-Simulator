using UnityEngine;

[CreateAssetMenu(fileName = "StockData", menuName = "Scriptable Objects/StockData")]
public class StockData : ScriptableObject
{
    public enum StockType
    {
        GameCartridge,
        GamingDevice,
        GamingCard,
        GamingFigure,
    }

    public string stockId;
    public string stockName;
    public StockType stockType;
    public GameObject prefab;
    public GameObject boxPrefab;
    public float purchasePrice;    
    public float defaultSellPrice;
    public Sprite productIcon;
    public int requiredReputation;
    public int desireUnlockDay = 1;
}
