using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class TaskManager : MonoBehaviour
{
    //Instance Varible
    public static TaskManager instance;

    //Data Related
    public TaskData[] taskDatas;
    public FacilityData cardCabinetData;

    //Task UI Related
    public TaskUI taskPrefab;
    public Transform content;
    public TMP_Text reputationText;
    public TMP_Text completedText;

    //Reputation Related
    public int reputation;

    //Task Progress
    private int[] progress;
    private TaskUI[] tasks;
    private int completedCount;

    //Stock Type Varible
    private List<StockData.StockType> soldStockTypes = new List<StockData.StockType>();

    //Event Related
    public static event System.Action ReputationChanged;

    private void Awake()
    {
        instance = this;
    }


    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }


    private void Start()
    {
        InitializeTasks();
        RefreshFacilityCount();
    }

    private void Update()
    {
        CheckMoneyBalance();
    }



    //Init
    private void InitializeTasks()
    {
        progress = new int[taskDatas.Length];
        tasks = new TaskUI[taskDatas.Length];

        for (int i = 0; i < taskDatas.Length; i++)
        {
            GameObject rowObject = PoolManager.instance.Get(taskPrefab.gameObject);
            rowObject.transform.SetParent(content, false);
            tasks[i] = rowObject.GetComponent<TaskUI>(); 
            tasks[i].Refresh(taskDatas[i], 0);
        }

        RefreshSummary();
    }

    //Progress Management Related
    public void AddProgress(TaskType type, int amount)
    {
        for (int i = 0; i < taskDatas.Length; i++)
        {
            TaskData data = taskDatas[i];

            if (data.taskType != type || progress[i] >= data.targetAmount)
            {
                continue;
            }

            int nextAmount = data.progressMode == TaskProgressMode.Accumulate ? progress[i] + amount : amount;
            nextAmount = Mathf.Clamp(nextAmount, 0, data.targetAmount);

            if (nextAmount == progress[i])
            {
                continue;
            }

            progress[i] = nextAmount;

            if (progress[i] == data.targetAmount)
            {
                reputation += data.reputationReward;
                completedCount++;
                RefreshSummary();
                ReputationChanged?.Invoke();
            }

            tasks[i].Refresh(data, progress[i]);
        }
    }

    private void RefreshSummary()
    {
        reputationText.text = string.Format("Reputation {0}", reputation);
        completedText.text = string.Format("Completed {0} / {1}", completedCount, taskDatas.Length);
    }

    /// <Area>
    /// Task Record Related
    /// <Area>
    //MoneyBalance Task Related
    private void CheckMoneyBalance()
    {
        int balance = Mathf.FloorToInt(GameManager.instance.playerController.money);
        AddProgress(TaskType.MoneyBlance, balance);

    }

    //StockSold Task Related

    private void HandleSaleCompleted(int amount)
    {
        AddProgress(TaskType.StockSold, amount);
        CountCustomerServed(amount);
        CountSoldStockTypes();
    }

    private void CountSoldStockTypes()
    {
        //Record Stock Quantity
        Checkout checkout = GameManager.instance.checkOut;
        int cartridges = checkout.CountStockByType(StockData.StockType.GameCartridge);
        int cards = checkout.CountStockByType(StockData.StockType.GamingCard);
        int devices = checkout.CountStockByType(StockData.StockType.GamingDevice);
        int figures = checkout.CountStockByType(StockData.StockType.GamingFigure);


        AddProgress(TaskType.GameCartridgeSold, cartridges);
        AddProgress(TaskType.GamingCardSold, cards);
        AddProgress(TaskType.GamingDeviceSold, devices);
        AddProgress(TaskType.GamingFigureSold, figures);

        //Record Stock Types
        RecordSoldStockType(StockData.StockType.GameCartridge, cartridges);
        RecordSoldStockType(StockData.StockType.GamingCard, cards);
        RecordSoldStockType(StockData.StockType.GamingDevice, devices);
        RecordSoldStockType(StockData.StockType.GamingFigure, figures);

        AddProgress(TaskType.DistinctStockTypesSold, soldStockTypes.Count);
    }

    private void RecordSoldStockType(StockData.StockType stockType, int amount)
    {
        if (amount > 0 && !soldStockTypes.Contains(stockType))
        {
            soldStockTypes.Add(stockType);
        }
    }

    //Facility Count Related
    private void RefreshFacilityCount()
    {
        Shelf[] shelves = FindObjectsByType<Shelf>();
        int shelfCount = 0;
        int cardCabinetCount = 0;

        foreach (Shelf shelf in shelves)
        {
            if (!shelf.isActiveAndEnabled)
            {
                continue;
            }

            shelfCount++;
            if (shelf.facilityData == cardCabinetData)
            {
                cardCabinetCount++;
            }
        }

        AddProgress(TaskType.FirstShelfPlaced, shelfCount);
        AddProgress(TaskType.CardCabinetPlaced, cardCabinetCount);
    }

    //CustomersServed Task Related
    private void CountCustomerServed(int amount)
    {
        if (amount > 0)
        {
            AddProgress(TaskType.CustomersServed, 1);
        }
    }

    /// <Area>
    /// Task Record Related
    /// <Area>

    //SubscribeEvents & UnsubscribeEvents
    private void SubscribeEvents()
    {
        Customer.SaleCompleted += HandleSaleCompleted;
        PlayerController.FacilityCountChanged += RefreshFacilityCount;
    }

    private void UnsubscribeEvents()
    {
        Customer.SaleCompleted -= HandleSaleCompleted;
        PlayerController.FacilityCountChanged -= RefreshFacilityCount;
    }
}
