using System.Collections.Generic;
using UnityEngine;

public class CheckoutStockListUI : MonoBehaviour
{
    //Prefab
    public GameObject stockRowPrefab;



    private List<CheckoutStockRowInformaiton> stockRows = new List<CheckoutStockRowInformaiton>();
    public void AddStock(StockData stockData)
    {
        for (int i = 0; i < stockRows.Count; i++)
        {
            if (stockRows[i].IsSameStock(stockData))
            {
                stockRows[i].IncreaseAmount();
                return;
            }
        }

        GameObject stockRowObject = PoolManager.instance.Get(stockRowPrefab);

        stockRowObject.transform.SetParent(transform,false);

        CheckoutStockRowInformaiton stockRow = stockRowObject.GetComponent<CheckoutStockRowInformaiton>();

        stockRow.Initialize(stockData);
        stockRows.Add(stockRow);
    }


    public void ClearStockList()
    {
        for (int i = 0; i < stockRows.Count; i++)
        {
            PoolManager.instance.Recycle( stockRows[i].gameObject,false);
        }

        stockRows.Clear();
    }
}
