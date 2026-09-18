using UnityEngine;

public class StockCardboardBox : CardBoardBox
{
    //Number of items packed
    [Header("Number of items")]
    public int Amount;
    [HideInInspector] public int currentAmount;

    //Check Variable
    public bool isHeld;

    //Component
    private Transform placement;

    //StockData of items packed
    [HideInInspector] public StockData stockData;

    protected override void Awake()
    {
        base.Awake();
        placement = transform.Find("Placement").GetComponent<Transform>();
    }


    public void CreateStock(StockData stockBasicData)
    {
        stockData=stockBasicData;
        for (int i = 0; i < Amount; i++)
        {
            Transform point = placement.GetChild(i);
            GameObject stock = PoolManager.instance.Get(stockBasicData.prefab.name);
            Rigidbody stockRb=stock.GetComponent<Rigidbody>();


            stock.transform.SetParent(point);
            stock.transform.localPosition = Vector3.zero;
            stock.transform.localRotation = Quaternion.identity;
            stockRb.isKinematic = true;

            Collider stockCollider = stock.GetComponent<Collider>();
            stockCollider.isTrigger=true;

        }
        currentAmount = Amount;
    }


    public GameObject TakeOneStock()
    {
        for(int i = 0;i < placement.childCount;i++)
        {
            Transform point =placement.GetChild(i);
            
            if(point.childCount>0)
            {
                GameObject stock=point.GetChild(0).gameObject;
                currentAmount--;
                return stock;
            }
        }
        return null;
    }



}