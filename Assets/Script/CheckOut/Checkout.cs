using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkout : MonoBehaviour
{
    //Scan Stcok
    public Transform scanPoint;

    public BoxCollider unscannedArea;
    public BoxCollider scannedArea;

    public float itemMoveDuration = 0.5f;

    private List<GameObject> checkoutItems = new List<GameObject>();
    private List<GameObject> unscannedItems = new List<GameObject>();

    public int totalItemAmount;
    private int scannedItemAmount;

    public float totalPrice;

    public CheckoutStockListUI stockListUI;

    //Paying
    private bool isPaying;


    //Queue
    public Transform[] queuePoints;
    [HideInInspector] public List<Customer> customers = new List<Customer>();

    private Customer currentCustomer;
    private int completedScanAmount;
    private float returnStackHeight;


    //Queueing Area
    public bool JoinQueue(Customer customer)
    {
        if (customers.Count >= queuePoints.Length) return false;

        customers.Add(customer);

        int index = customers.Count - 1;

        Transform lookTarget; //Customer Facing

        if (index == 0)
        {
            lookTarget = transform;
        }
        else
        {
            lookTarget = queuePoints[index - 1];
        }

        customer.GoToQueuePoint(queuePoints[index].position, lookTarget);

        return true;
    }

    public bool IsFirst(Customer customer)
    {
        return customers[0] == customer;
    }

    public void LeaveQueue(Customer customer)
    {
        customers.Remove(customer);

        for (int i = 0; i < customers.Count; i++)
        {
            Transform lookTarget;

            if (i == 0)
            {
                lookTarget = transform;
            }
            else
            {
                lookTarget = queuePoints[i - 1];
            }

            customers[i].GoToQueuePoint(queuePoints[i].position, lookTarget);
        }
    }
        //Scan Stock Area
        public void BeginCheckout(Customer customer)
    {
        List<GameObject> stocks = customer.TakeAllPurchasedStocks();

        currentCustomer = customer;
        totalItemAmount = stocks.Count;
        scannedItemAmount = 0;

        for (int i = 0; i < stocks.Count; i++)
        {
            GameObject stock = stocks[i];
            Rigidbody stockRigidbody =stock.GetComponent<Rigidbody>();

            checkoutItems.Add(stock);
            unscannedItems.Add(stock);

            //The state before placement is the kinematic state.
            stockRigidbody.isKinematic = true;

            stock.transform.SetParent(null, true);
            stock.transform.rotation = unscannedArea.transform.rotation;
            stock.GetComponent<Rigidbody>().isKinematic = true;

            Collider stockCollider = stock.GetComponent<Collider>();
            stockCollider.isTrigger = false;

            stock.SetActive(true);
            stock.transform.position = GetAreaPosition(unscannedArea, i, totalItemAmount, stock);

            //Enable gravity after placement
            stockRigidbody.isKinematic = false;
        }
    }

    public bool TryMoveToScannedArea(GameObject stock)
    {
        if (!checkoutItems.Contains(stock)) return false;
        if (!unscannedItems.Contains(stock)) return true;

        unscannedItems.Remove(stock);

        //Checkout Middle Area 
        Vector3 scanPosition = GetScanPosition(stock);

        Vector3 targetPosition = GetAreaPosition(scannedArea,scannedItemAmount,totalItemAmount, stock);
        scannedItemAmount++;
        StartCoroutine(MoveItemToScannedArea(stock,scanPosition, targetPosition));

        return true;

    }


    private Vector3 GetScanPosition(GameObject stock)
    {
        Collider stockCollider = stock.GetComponent<Collider>();

        float pivotToBottom = stock.transform.position.y - stockCollider.bounds.min.y;
        Vector3 position = scanPoint.position;
        position += Vector3.up * pivotToBottom;

        return position;
    }

    private Vector3 GetAreaPosition(BoxCollider area, int index, int total, GameObject stock)
    {
        int columnAmount = Mathf.CeilToInt(Mathf.Sqrt(total));
        int rowAmount =Mathf.CeilToInt((float)total / columnAmount);

        int column = index % columnAmount;
        int row = index / columnAmount;

        float cellWidth =area.size.x / columnAmount;
        float cellLength =area.size.z / rowAmount;

        float positionX = area.center.x -area.size.x / 2f + cellWidth * (column + 0.5f);
        float positionZ = area.center.z - area.size.z / 2f +cellLength * (row + 0.5f);
        float positionY = area.center.y - area.size.y / 2f;


        positionX += Random.Range(-cellWidth * 0.2f,cellWidth * 0.2f);
        positionZ += Random.Range( -cellLength * 0.2f,cellLength * 0.2f);

        Vector3 localPosition = new Vector3( positionX, positionY,positionZ);
        Vector3 worldPosition =area.transform.TransformPoint(localPosition);
        
        Collider stockCollider =stock.GetComponent<Collider>();

        float pivotToBottom =stock.transform.position.y -stockCollider.bounds.min.y;
        worldPosition += Vector3.up * pivotToBottom;
        return worldPosition;
    }


    public int CountStockByType(StockData.StockType stockType)
    {
        int amount = 0;

        foreach (GameObject stockObject in checkoutItems)
        {
            StockData data = stockObject.GetComponent<Stock>().stockBasicData;

            if (data.stockType == stockType)
            {
                amount++;
            }
        }

        return amount;
    }

    public void ResetForNewDay()
    {
        StopAllCoroutines();
        returnStackHeight = 0f;

        if (currentCustomer != null)
        {
            currentCustomer.ReturnUnpaidStocks(checkoutItems);
        }

        customers.Clear();
        scannedItemAmount = 0;
        ClearCheckoutItems();
    }

    public void PutAsideStock(GameObject stock)
    {
        stock.transform.rotation = scannedArea.transform.rotation;
        stock.SetActive(true);
        Bounds bounds = stock.GetComponent<Collider>().bounds;
        Vector3 position = scannedArea.transform.TransformPoint(scannedArea.center);
        position.y += returnStackHeight + bounds.extents.y;
        stock.transform.position += position - bounds.center;
        returnStackHeight += bounds.size.y + 0.01f;
        stock.GetComponent<Collider>().isTrigger = false;
        stock.GetComponent<Rigidbody>().isKinematic = false;
    }

    public void ClearCheckoutItems() //When Customer finishing paying use this method
    {
        for (int i = 0; i < checkoutItems.Count; i++)
        {
            PoolManager.instance.Recycle(checkoutItems[i]);
        }

        checkoutItems.Clear();
        unscannedItems.Clear();
        totalPrice = 0;
        completedScanAmount = 0;
        totalItemAmount = 0;
        currentCustomer = null;
        isPaying = false;

        //Checkout UI List Area 
        stockListUI.ClearStockList();

    }


    private IEnumerator MoveItemToScannedArea(GameObject stock, Vector3 scanPosition, Vector3 targetPosition)
    {
        Rigidbody stockRigidbody = stock.GetComponent<Rigidbody>();

        //The state before moveing is the kinematic state.
        stockRigidbody.isKinematic = true;

        yield return StartCoroutine(MoveItem(stock,scanPosition));

        //Scan and Display All Stock Price
        Stock stockComponent = stock.GetComponent<Stock>();
        stockListUI.AddStock(stockComponent.stockBasicData);
        totalPrice += stockComponent.stockBasicData.defaultSellPrice;

        yield return StartCoroutine(MoveItem(stock,targetPosition ));


        completedScanAmount++;


        //Enable kinmeatic after moving 
        stockRigidbody.isKinematic = false;

    }


    private IEnumerator MoveItem(GameObject stock, Vector3 targetPosition)
    {
        Rigidbody stockRigidbody = stock.GetComponent<Rigidbody>();

        Vector3 startPosition = stock.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < itemMoveDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01( elapsedTime / itemMoveDuration);
            stock.transform.position = Vector3.Lerp(startPosition, targetPosition, progress );
            yield return null;
        }

        stock.transform.position = targetPosition;
    }

    //Paying Area
    public void ConfirmCheckout()
    {
        if (currentCustomer == null) return;
        if (completedScanAmount != totalItemAmount) return;
        if (isPaying) return;

        isPaying = true;
        currentCustomer.StartPaying();
    }


}

