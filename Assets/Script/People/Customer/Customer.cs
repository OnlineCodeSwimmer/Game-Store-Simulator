using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;

public class Customer : MonoBehaviour
{

    //Class Data
    [System.Serializable]
    public class CustomerShoppingItem
    {
        public StockData stockData;
        public int amount;

        public CustomerShoppingItem(StockData stockData, int amount)
        {
            this.stockData = stockData;
            this.amount = amount;
        }
    }


    //Eunm
    public enum CustomerState
    {
        Idle,
        GoingToStore,
        Shopping,
        GoingToQueue,
        GoingToExit

    }

    public CustomerState currentState;
    private NavMeshAgent navAgent;


    //Purchase intention
    [Header("Purchase intention")]
    public StockData[] purchasableStocks;

    public int minProductKinds = 1;
    public int maxProductKinds = 3;

    public int minProductAmount = 1;
    public int maxProductAmount = 3;

    public StockData[] fixedPurchaseStocks;

    private List<CustomerShoppingItem> shoppingList = new List<CustomerShoppingItem>();

    //Shopping Variable
    private ShelfSpace targetShelf;
    private CustomerShoppingItem targetShoppingItem;
    private List<GameObject> takenStocks = new List<GameObject>();

    //Shopping Component
    [Header("Shopping Component")]
    public GameObject cash;
    private Transform stockStoragePoint;


    //Move
    private Transform storeDestination;
    private Transform exitDestination;

    //Queue
    private Transform queueLookTarget;

    //Base Component
    private Animator animator;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        stockStoragePoint = transform.Find("StockStoragePoint");
    }


    private void Update()
    {
        ExecuteState();
        animator.SetFloat("MoveSpeed", navAgent.velocity.magnitude);
        UpdateQueueFacing();
    }


    //Spawn Init
    public void SpawnAndShop( Vector3 startPosition,Quaternion startRotation,Transform newStoreDestination,Transform newExitDestination)
    {
        StopAllCoroutines();

        storeDestination = newStoreDestination;
        exitDestination = newExitDestination;

        queueLookTarget = null;
        targetShelf = null;
        targetShoppingItem = null;

        cash.SetActive(false);

        transform.SetParent(null, true);

        navAgent.enabled = true;
        navAgent.Warp(startPosition);
        transform.SetPositionAndRotation(startPosition, startRotation);

        GenerateShoppingList();

        currentState = CustomerState.GoingToStore;
        WalkTo(storeDestination.position);
    }






    //Action Logic
    private void ExecuteState()
    {
        if (currentState == CustomerState.Idle) return;
        if (navAgent.pathPending) return;

        if (navAgent.remainingDistance <= navAgent.stoppingDistance)
        {
            StateRunning();
        }
    }

    private void StateRunning()
    {
        switch (currentState)
        {
            case CustomerState.GoingToStore:
                ShelfSpace shelf = FindTargetShelf();

                if (shelf != null)
                {
                    GoToShelf(shelf);
                }
                else
                {
                    GoToExit();
                }

                break;

            case CustomerState.Shopping:
                StopWalking();
                FaceTargetShelf();
                StartCoroutine(WaitAtShelf());
                break;

            case CustomerState.GoingToQueue:
                StopWalking();
                navAgent.updateRotation = false;

                if (GameManager.instance.checkOut.IsFirst(this))
                {
                    GameManager.instance .checkOut .BeginCheckout(this);
                }

                break;

            case CustomerState.GoingToExit:
                StopWalking();
                PoolManager.instance.Recycle(gameObject);
                break;
        }
    }

    private void GoToShelf(ShelfSpace shelf)
    {
        targetShelf = shelf;
        Facility facility = targetShelf.GetComponentInParent<Facility>();
        Vector3 shelfPosition = facility.GetRandomCustomerPosition();
        WalkTo(shelfPosition);
        currentState = CustomerState.Shopping;
    }

    private void StopWalking()
    {
        navAgent.isStopped = true;
        navAgent.ResetPath();
        currentState = CustomerState.Idle;
    }


    public void WalkTo(Vector3 destination)
    {
        queueLookTarget = null;
        navAgent.updateRotation = true;
        navAgent.isStopped = false;
        navAgent.SetDestination(destination);
    }

    private void GoToExit()
    {
        currentState = CustomerState.GoingToExit;
        WalkTo(exitDestination.position);
    }

    private void FaceTargetShelf()
    {
        Vector3 direction = targetShelf.transform.position - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private IEnumerator WaitAtShelf()
    {
        yield return new WaitForSeconds(1f);
        animator.SetTrigger("Grab");
    }



    //Shopping Function
    private void GenerateShoppingList()
    {
        shoppingList.Clear();

        List<StockData> availableStocks = new List<StockData>(purchasableStocks);

        //Fix Intention
        for (int i = 0; i < fixedPurchaseStocks.Length; i++)
        {
            StockData fixedStock = fixedPurchaseStocks[i];
            int randomAmount = Random.Range(minProductAmount, maxProductAmount + 1);
            CustomerShoppingItem shoppingItem = new CustomerShoppingItem(fixedStock, randomAmount);
            shoppingList.Add(shoppingItem);
            availableStocks.Remove(fixedStock);
        }

        //Random Intention
        int productKinds = Random.Range(minProductKinds, Mathf.Min(maxProductKinds, availableStocks.Count) + 1);

        for (int i = 0; i < productKinds; i++)
        {
            int randomIndex = Random.Range(0, availableStocks.Count);
            StockData selectedStock = availableStocks[randomIndex];
            int amount = Random.Range(minProductAmount, maxProductAmount + 1);
            shoppingList.Add(new CustomerShoppingItem(selectedStock, amount));
            availableStocks.RemoveAt(randomIndex);
        }
    }


    private ShelfSpace FindTargetShelf()
    {
        if (shoppingList == null) return null;

        ShelfSpace[] shelves = FindObjectsByType<ShelfSpace>();

        foreach (CustomerShoppingItem shoppingItem in shoppingList)
        {
            foreach (ShelfSpace shelf in shelves)
            {
                if (shelf.currentStockBasicData == shoppingItem.stockData)
                {
                    if (shelf.currentStockAmount > 0)
                    {
                        targetShoppingItem = shoppingItem;
                        return shelf;
                    }
                }
            }

        }
        return null;
    }


    private void StoreTakenStock(GameObject stockObject)
    {
        takenStocks.Add(stockObject);
        stockObject.transform.SetParent(stockStoragePoint);
        stockObject.transform.localPosition = Vector3.zero;
        stockObject.transform.localRotation = Quaternion.identity;
        stockObject.SetActive(false);
    }



    //Queueing
    private void GoToCheckout()
    {
        Checkout checkoutQueue = GameManager.instance.checkOut;

        bool joinQueue =checkoutQueue.JoinQueue(this);

        if (!joinQueue)
        {
            GoToExit();
        }
    }

    
    public void GoToQueuePoint(Vector3 position,Transform lookTarget) 
    {
        currentState =CustomerState.GoingToQueue;
        WalkTo(position);

        queueLookTarget = lookTarget;
    }

    private void UpdateQueueFacing()
    {
        if (currentState == CustomerState.Idle && queueLookTarget != null)
        {
            Vector3 direction = queueLookTarget.position - transform.position;
            direction.y = 0f;
            transform.rotation =Quaternion.LookRotation(direction);
            
        }
    }



    //Paying
    public void StartPaying()
    {
        animator.SetTrigger("Pay");
    }

    public void CashDisplay()
    {
        cash.SetActive(true);
    }

    public List<GameObject> TakeAllPurchasedStocks()
    {
        List<GameObject> stocks = new List<GameObject>(takenStocks);
        takenStocks.Clear();
        return stocks;
    }




    //Animaiton Event
    public void TakeOneItem()
    {
        //Grab 
        if (targetShelf.currentStockBasicData ==targetShoppingItem.stockData)
        {
            if (targetShelf.currentStockAmount > 0)
            {
                GameObject stockObject = targetShelf.TakeOneStock();
                StoreTakenStock(stockObject);
                targetShoppingItem.amount--;
                if (targetShoppingItem.amount <= 0)
                {
                    shoppingList.Remove(targetShoppingItem);
                }
            }
        }


    }


    public void CheckContinueShopping()
    {
        /*
         If the current shelf is empty or the item currently being purchased has been completed, 
         proceed to check the next item or scan the store for other available items to purchase.
        */

        ShelfSpace nextShelf = FindTargetShelf();


        if (nextShelf == null)
        {
            GoToCheckout();           
            return;
        }

        Facility nextFacility = nextShelf.GetComponentInParent<Facility>();
        Facility targetFacility = targetShelf.GetComponentInParent<Facility>();

        if (nextFacility == targetFacility)
        {
            targetShelf = nextShelf;
            StartCoroutine(WaitAtShelf());
            return;
        }

        GoToShelf(nextShelf);
    }

    public void FinishPay()
    {
        cash.SetActive(false);

        Checkout checkOut = GameManager.instance.checkOut;

        GameManager.instance.playerController.money += checkOut.totalPrice;

        checkOut.ClearCheckoutItems();
        checkOut.LeaveQueue(this);
        GoToExit();
     }
}

