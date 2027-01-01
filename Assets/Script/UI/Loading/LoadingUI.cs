using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingUI : MonoBehaviour
{
    //progress Variable
    [Header("Progress UI Variable")]
    public Slider progressBar;
    public TMP_Text percentageText;
    public TMP_Text loadingText;

    public void Init()
    {
        loadingText.text = string.Format("LOADING {0}", SceneLoader.targetSceneName.ToUpperInvariant());

        UpdateProgress(0f);
    }

    public void UpdateProgress(float progress)
    {
        progressBar.value = progress;

        percentageText.text = string.Format("{0}%", Mathf.FloorToInt(progress * 100f));

        progressBar.fillRect.gameObject.SetActive(progress > 0f);
    }
}
