using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;

public class Customer : MonoBehaviour
{
    public static event System.Action<int> SaleCompleted;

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
        Wandering,
        GoingToArcade,
        PlayingArcade,
        GoingToQueue,
        GoingToExit

    }

    public CustomerState currentState;
    private NavMeshAgent navAgent;
    private int defaultAreaMask;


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
    private Dictionary<GameObject, ShelfSpace> stockOrigins = new Dictionary<GameObject, ShelfSpace>();

    //Shopping Component
    [Header("Shopping Component")]
    public GameObject cash;
    private Transform stockStoragePoint;

    //Play Arcade Variable
    [Header("Arcade Intention")]
    public float arcadeNeedChance = 0.25f;
    public float shoppingAfterArcadeChance = 0.5f;
    private Arcade targetArcadeMachine;
    public FacilityData[] arcadeDesirePool;

    //Wandering
    [Header(("Wandering Setting"))]
    public float wanderDuration = 30f;
    public float wanderRadius = 20f;
    public float wanderPauseTime = 1f;

    //Move
    private Transform storeDestination;
    private Transform exitDestination;

    //Queue
    [Header("Queue")]
    private Transform queueLookTarget;
    public float queueWaitDuration = 30f;

    //Base Component
    private Animator animator;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        defaultAreaMask = navAgent.areaMask;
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

        transform.SetPositionAndRotation(startPosition, startRotation);
        navAgent.enabled = true;
        navAgent.Warp(startPosition);

        GenerateShoppingList();

        currentState = CustomerState.GoingToStore;
        WalkTo(storeDestination.position);
    }






    //Action Logic
    private void ExecuteState()
    {
        if (currentState == CustomerState.Wandering) return;
        if (currentState == CustomerState.Idle || currentState == CustomerState.PlayingArcade) return;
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

                if (!HasFacility())
                {
                    GoToExit();
                    break;
                }

                if (Random.value < arcadeNeedChance && TryGoToArcade())
                {
                    break;
                }


                ShelfSpace shelf = FindTargetShelf();

                if (shelf != null)
                {
                    GoToShelf(shelf);
                }
                else
                {
                    StartCoroutine(WanderInStore());
                }
                break;

            case CustomerState.Shopping:
                StopWalking();
                FaceTargetShelf();
                StartCoroutine(WaitAtShelf());
                break;

            case CustomerState.GoingToArcade:

                StopWalking();

                //Turn to Arcade
                navAgent.updateRotation = false;
                Vector3 direction = targetArcadeMachine.transform.position - transform.position;
                direction.y = 0f;
                transform.rotation = Quaternion.LookRotation(direction);

                currentState = CustomerState.PlayingArcade;
                StartCoroutine(targetArcadeMachine.PlayGame(this));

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
                ReturnToPool();
                break;
        }
    }

    public void ResetForNewDay()
    {
        StopAllCoroutines();

        if (targetArcadeMachine != null)
        {
            targetArcadeMachine.isOccupied = false;
            targetArcadeMachine.screenImage.enabled = false;
            targetArcadeMachine = null;
        }

        if (currentState != CustomerState.GoingToExit)
        {
            ReturnUnpaidStocks(takenStocks);
        }

        ReturnToPool();
    }

    public void ReturnUnpaidStocks(List<GameObject> stocks)
    {
        foreach (GameObject stock in stocks)
        {
            ShelfSpace shelf = stockOrigins[stock];
            StockData data = stock.GetComponent<Stock>().stockBasicData;
            Transform point = null;

            if (shelf != null && shelf.isActiveAndEnabled && shelf.GetComponentInParent<Facility>().enabled)
            {
                point = shelf.TryPlaceStock(data);
            }

            stock.transform.SetParent(null, true);
            stock.transform.localScale = data.prefab.transform.localScale;
            stock.GetComponent<Rigidbody>().isKinematic = true;
            stock.GetComponent<Collider>().isTrigger = true;

            if (point == null)
            {
                GameManager.instance.checkOut.PutAsideStock(stock);
                continue;
            }

            stock.transform.SetPositionAndRotation(point.position, point.rotation);
            stock.transform.SetParent(point, true);
            stock.SetActive(true);
        }

        stocks.Clear();
    }

    private void ReturnToPool()
    {
        StopWalking();
        navAgent.enabled = false;
        navAgent.areaMask = defaultAreaMask;

        foreach (GameObject stock in takenStocks)
        {
            PoolManager.instance.Recycle(stock);
        }

        takenStocks.Clear();
        stockOrigins.Clear();
        PoolManager.instance.Recycle(gameObject);
    }

    private void GoToShelf(ShelfSpace shelf)
    {
        targetShelf = shelf;
        Shelf facility = targetShelf.GetComponentInParent<Shelf>();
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
                if (!shelf.GetComponentInParent<Facility>().enabled) continue; //Items on the shelf cannot be purchased even if they are in preview status.StoreWalkableStoreWalkableStoreWalkableStoreWalkableStoreWalkable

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
        stockOrigins[stockObject] = targetShelf;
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
            StartCoroutine(WanderInStore(true));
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

    //Playing Arcade
    private bool TryGoToArcade()
    {
        if (arcadeDesirePool.Length == 0) return false;

        int randomIndex = Random.Range(0, arcadeDesirePool.Length);
        FacilityData desiredArcade = arcadeDesirePool[randomIndex];

        Arcade[] machines = FindObjectsByType<Arcade>();
        
        foreach (Arcade machine in machines)
        {
            if (machine.facilityData != desiredArcade) continue;
            if (!machine.enabled || machine.isOccupied) continue;

            machine.isOccupied = true;
            targetArcadeMachine = machine;

            WalkTo(machine.customerPoint.position);

            currentState = CustomerState.GoingToArcade;

            return true;
        }

        return false;
    }

    public void FinishPlayingArcade()
    {
        targetArcadeMachine = null;

        if (Random.value >= shoppingAfterArcadeChance)
        {
            GoToExit();
            return;
        }

        ShelfSpace shelf = FindTargetShelf();

        if (shelf != null)
        {
            GoToShelf(shelf);
        }
        else
        {
            GoToExit();
        }
    }


    //Wandering

    private IEnumerator WanderInStore(bool waitForQueue = false)
    {

        StopWalking();
        currentState = CustomerState.Wandering;

        float duration = waitForQueue ? queueWaitDuration : wanderDuration; //Check if it is at wait queue state
        float endTime = Time.time + duration;

        //Lock the pathfinding range to the store area
        int originalAreaMask = navAgent.areaMask;
        int storeMask = 1 << NavMesh.GetAreaFromName("StoreWalkable");
        navAgent.areaMask = storeMask;

        NavMeshPath path = new NavMeshPath();
        bool hasWanderDestination = false;

        float nextMoveTime = Time.time;//Inital short stop time 
        Checkout checkoutQueue = GameManager.instance.checkOut;


        while (Time.time < endTime)
        {
            //A spot in the team has opened up,immediately stop wandering and join the queue.
            if (waitForQueue && checkoutQueue.customers.Count < checkoutQueue.queuePoints.Length)
            {
                navAgent.areaMask = originalAreaMask;
                checkoutQueue.JoinQueue(this);
                yield break;
            }



            if (!navAgent.pathPending && (!navAgent.hasPath || navAgent.remainingDistance <= navAgent.stoppingDistance))
            {
                //Stop for a moment at the destination.
                if (hasWanderDestination)
                {
                    hasWanderDestination = false;
                    navAgent.isStopped = true;
                    navAgent.ResetPath();

                    nextMoveTime = Time.time + wanderPauseTime;
                }

                if (Time.time >= nextMoveTime)
                {
                    Vector2 offset = Random.insideUnitCircle * wanderRadius;
                    Vector3 randomPosition = navAgent.nextPosition + new Vector3(offset.x, 0f, offset.y);

                    if (NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, 1f, storeMask))
                    {
                        if (navAgent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                        {
                            WalkTo(hit.position);
                            hasWanderDestination = true;
                        }
                    }
                }
            }
            yield return null;
        }

        navAgent.areaMask = originalAreaMask;
        GoToExit();
    }

    private bool HasFacility()
    {
        Facility[] facilities = FindObjectsByType<Facility>();

        foreach (Facility facility in facilities)
        {
            if (facility.enabled) return true;
        }

        return false;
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

        SaleCompleted?.Invoke(checkOut.totalItemAmount);

        checkOut.ClearCheckoutItems();
        checkOut.LeaveQueue(this);
        GoToExit();
     }
}

