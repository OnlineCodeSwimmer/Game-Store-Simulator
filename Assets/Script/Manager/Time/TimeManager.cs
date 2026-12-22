using UnityEngine;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    //Instance 
    public static TimeManager instance;

    //Time Progress Related (Hour & Minute)
    private const int OpeningMinute = 17 * 60;
    private const int ClosingMinute = 18 * 60;
    public int currentMinutes = OpeningMinute;
    private float elapsedSeconds;

    //Day Progress
    public int currentDay = 1;

    //HUD Varible
    public RectTransform endDayHud;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        AdvanceClock();
    }

    //Time advancement (Hour & Minute)
    private void AdvanceClock()
    {
        if (currentMinutes >= ClosingMinute)
        {
            if (!endDayHud.gameObject.activeSelf)
            {
                StartCoroutine(ShowEndDayHud());
            }
            return;
        }

        elapsedSeconds += Time.deltaTime;
        currentMinutes = Mathf.Min(OpeningMinute + Mathf.FloorToInt(elapsedSeconds), ClosingMinute);
    }

    //Day Related
    public void StartNextDay()
    {
        if (currentMinutes < ClosingMinute) return;

        currentDay++;
        elapsedSeconds = 0f;
        currentMinutes = OpeningMinute;
        endDayHud.gameObject.SetActive(false);
    }



    //End Hud Display Animation
    private IEnumerator ShowEndDayHud()
    {
        Vector2 target = endDayHud.anchoredPosition;
        Vector2 start = new Vector2(target.x, -endDayHud.rect.height);

        endDayHud.anchoredPosition = start;
        endDayHud.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < 0.25f && currentMinutes >= ClosingMinute)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / 0.25f);
            endDayHud.anchoredPosition = Vector2.Lerp(start, target, progress);
            yield return null;
        }

        endDayHud.anchoredPosition = target;
    }


}
