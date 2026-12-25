using UnityEngine;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    //Instance 
    public static TimeManager instance;

    //Time Progress Related (Hour & Minute)
    private const int OpeningMinute = 17 * 60+30;
    public const int ClosingMinute = 18 * 60;
    public int currentMinutes = OpeningMinute;
    private float elapsedSeconds;

    //Day Progress
    public int currentDay = 1;
    private bool isChangingDay;

    //HUD Varible
    public RectTransform endDayHud;
    public CanvasGroup fadeCanvasGroup;
    private const float FadeDuration = 0.5f;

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
        if (isChangingDay)
        {
            return;
        }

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
        if (currentMinutes < ClosingMinute || isChangingDay)
        {
            return;
        }

        StartCoroutine(ChangeDay());
    }

    private IEnumerator ChangeDay()
    {
        isChangingDay = true;
        endDayHud.gameObject.SetActive(false);
        InputManager.instance.inputSystem.Player.Disable();

        yield return Fade(0f, 1f);

        currentDay++;
        BankManager.instance.AddDailyInterest();
        BankManager.instance.CheckLoanDue();
        elapsedSeconds = 0f;
        currentMinutes = OpeningMinute;
        GameManager.instance.playerController.ResetToSpawn();
        ResetPedestrians();
        ResetCustomers();

        yield return new WaitForSecondsRealtime(0.5f);
        yield return Fade(1f, 0f);

        InputManager.instance.inputSystem.Player.Enable();
        isChangingDay = false;
    }

    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;

        while (elapsed < FadeDuration)
        {
            fadeCanvasGroup.alpha = Mathf.SmoothStep(startAlpha, targetAlpha, elapsed / FadeDuration);
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }

    private void ResetPedestrians()
    {
        Pedestrian[] pedestrians = FindObjectsByType<Pedestrian>();

        foreach (Pedestrian pedestrian in pedestrians)
        {
            pedestrian.ReturnToPool();
        }

        SpawnPedestrians[] spawners = FindObjectsByType<SpawnPedestrians>();

        foreach (SpawnPedestrians spawner in spawners)
        {
            spawner.RestartSpawning();
        }
    }


    private void ResetCustomers()
    {
        GameManager.instance.checkOut.ResetForNewDay();

        foreach (Customer customer in FindObjectsByType<Customer>())
        {
            customer.ResetForNewDay();
        }

        foreach (SpawnCustomers spawner in FindObjectsByType<SpawnCustomers>())
        {
            if (spawner.isActiveAndEnabled)
            {
                spawner.RestartSpawning();
            }
        }
    }

    //End Hud Display Animation
    private IEnumerator ShowEndDayHud()
    {
        Vector2 target = endDayHud.anchoredPosition;
        Vector2 start = new Vector2(target.x, -endDayHud.rect.height);

        endDayHud.anchoredPosition = start;
        endDayHud.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < 0.25f && currentMinutes >= ClosingMinute && !isChangingDay)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / 0.25f);
            endDayHud.anchoredPosition = Vector2.Lerp(start, target, progress);
            yield return null;
        }

        endDayHud.anchoredPosition = target;
    }


}
