using UnityEngine;
using static SpawnBoxButton;

public class SpawnBoxButton : MonoBehaviour
{
    //Enum
    public enum BoxType
    {
        StockBox,
        FacilityBox
    }

    public BoxType boxType;




    //Setting
    [Header("Setting")]
    public SpawnCardboardBoxPoint boxSpawner;
    public GameObject boxPrefab;
    public StockData stockData;
    public FacilityData facilityData;

    public void ClickSpawnBox()
    {
        switch (boxType)
        { 
            case BoxType.StockBox:
                boxSpawner.SpawnStockBox(boxPrefab, stockData);
                break;

            case BoxType.FacilityBox:
                boxSpawner.SpawnFacilityBox(boxPrefab, facilityData);
                break;
        }

    }
}

