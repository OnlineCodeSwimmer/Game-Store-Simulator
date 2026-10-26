using System.Linq;
using UnityEngine;
using System.Collections.Generic;


public class ShelfSpace : MonoBehaviour
{
    //Allow place stock information
    [Header("Shelf Information")]
    public StockData.StockType[] allowStockTtype;
    public int maxStockAmount;

    //Place Point Variable
    [Header("Place Point Variable")]
    public float placePointYOffset;
    public float placePointZOffset;
    public Vector3 placePointRotation;
    public bool useCustomPointRotation;
    private Transform[] placePoint;

    //Check Variable
    [HideInInspector] public StockData currentStockBasicData;
    [HideInInspector] public int currentStockAmount;

    //Component
    private BoxCollider col;
    private ShelfLable shelfLable;

    private void Awake()
    {
        col = GetComponent<BoxCollider>();
        shelfLable= GetComponentInChildren<ShelfLable>(true); 
    }

    private void Start()
    {
        GeneratePlacePoint();
    }


    //Place Stock
    public Transform TryPlaceStock(StockData stockBasicData)
    {
        if (stockBasicData == null) return null;
        if (!allowStockTtype.Contains(stockBasicData.stockType)) return null;
        if (currentStockBasicData != null && currentStockBasicData!=stockBasicData) return null;
        if(currentStockAmount>=maxStockAmount) return null;

        Transform targetPoint=null;

        foreach (Transform point in placePoint)
        {
            if (point.childCount == 0)
            {
                targetPoint = point;
                break;
            }
        }

         if (currentStockBasicData==null)
        {
            currentStockBasicData = stockBasicData;
        }

         if(shelfLable!=null)
        {
            shelfLable.Show(currentStockBasicData);
        }

        currentStockAmount++;
        return targetPoint;
    }




    private void GeneratePlacePoint()
    {
        placePoint = new Transform[maxStockAmount];

        float distance;
        if (maxStockAmount > 1)
        {
            distance = col.size.z / (maxStockAmount - 1) + placePointZOffset;
        }
        else
        {
            distance=0;
        }

        float lastPoint = col.center.z - col.size.z / 2;

        for(int i = 0; i < maxStockAmount; i++)
        {
            GameObject point = new GameObject($"Point{i+1}");
            point.transform.SetParent(transform);

            if (useCustomPointRotation)
            {
                point.transform.rotation = Quaternion.Euler(placePointRotation);
            }

            float positionZ = lastPoint + i * distance;
            point.transform.localPosition = new Vector3(col.center.x, col.center.y + placePointYOffset, positionZ);
            placePoint[i] = point.transform;
        }

    }

    //Remove Stock
    public GameObject TakeOneStock()
    {
        GameObject stockObject = null;

        for (int i = placePoint.Length - 1; i >= 0; i--)
        {
            if (placePoint[i].childCount > 0)
            {
                stockObject = placePoint[i].GetChild(0).gameObject;
                stockObject.transform.SetParent(null);
                break;
            }
        }

        RemoveStock();
        return stockObject;
    }

    public void RemoveStock()
    {
        currentStockAmount--;
        if (currentStockAmount <= 0)
        {
            currentStockBasicData = null;
            currentStockAmount = 0;

            if (shelfLable != null)
            {
                shelfLable.Hide();
            }
        }


    }
}
