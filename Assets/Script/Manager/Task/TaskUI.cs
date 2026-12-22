using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskUI : MonoBehaviour
{
    public TMP_Text taskNameText;
    public TMP_Text descriptionText;
    public TMP_Text progressText;
    public TMP_Text rewardText;
    public Slider progressBar;
    public Image background;

    public void Refresh(TaskData data, int amount)
    {
        bool completed = amount >= data.targetAmount;

        taskNameText.text = data.taskName;
        descriptionText.text = data.description;
        progressText.text = string.Format("{0} / {1}", amount, data.targetAmount);
        rewardText.text = completed ? "Awarded" : string.Format("+{0} Reputation", data.reputationReward);
        progressBar.maxValue = data.targetAmount;
        progressBar.value = amount;
        background.color = completed ? new Color(0.91f, 0.99f, 0.91f) : new Color(0.985f, 0.99f, 1f);
    }
}