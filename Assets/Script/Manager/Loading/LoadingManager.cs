using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    //Loading UI
    [Header("Loading UI")]
    public LoadingUI loadingUI;
    public CanvasGroup fadePanel;

    //Loading Setting
    [Header("Loading Setting")]
    public float loadingDuration = 3f;
    public float finishDelay = 0.3f;
    public float fadeDuration = 0.5f;
    public AnimationCurve loadingCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private void Start()
    {
        loadingUI.Init();

        StartCoroutine(LoadScene());
    }


    //Load Scene
    private IEnumerator LoadScene()
    {
        fadePanel.alpha = 1f;

        yield return Fade(1f, 0f);

        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneLoader.targetSceneName);
        operation.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float timeProgress = Mathf.Clamp01(elapsedTime / loadingDuration);
            float progress = Mathf.Clamp01(loadingCurve.Evaluate(timeProgress)) * 0.95f;

            loadingUI.UpdateProgress(progress);

            yield return null;
        }

        loadingUI.UpdateProgress(0.95f);

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        loadingUI.UpdateProgress(1f);

        yield return new WaitForSecondsRealtime(finishDelay);
        yield return Fade(0f, 1f);

        operation.allowSceneActivation = true;
    }


    //Fade Effect
    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            fadePanel.alpha = Mathf.SmoothStep(startAlpha, targetAlpha, elapsedTime / fadeDuration);

            yield return null;
        }

        fadePanel.alpha = targetAlpha;
    }
}
