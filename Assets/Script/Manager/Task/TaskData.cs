using UnityEngine;

public enum TaskType
{
    StockSold,
    MoneyBlance,
    FirstShelfPlaced,
    CustomersServed,
    CardCabinetPlaced,
    GameCartridgeSold,
    GamingCardSold,
    GamingDeviceSold,
    GamingFigureSold,
    DistinctStockTypesSold
}

public enum TaskProgressMode
{
    Accumulate,
    CurrentValue
}

[CreateAssetMenu(menuName = "Scriptable Objects/Task Data")]
public class TaskData : ScriptableObject
{
    public TaskType taskType;
    public TaskProgressMode progressMode;
    public string taskName;
    public string description;
    public int targetAmount;
    public int reputationReward;
}