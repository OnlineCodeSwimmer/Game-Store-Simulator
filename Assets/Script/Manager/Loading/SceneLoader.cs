using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static string targetSceneName;

    public static void LoadScene(string sceneName)
    {
        targetSceneName = sceneName;
        SceneManager.LoadSceneAsync("Loading");
    }
}
