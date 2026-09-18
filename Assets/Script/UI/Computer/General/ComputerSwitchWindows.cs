using UnityEngine;
using UnityEngine.EventSystems;

public class ComputerSwitchWindows : MonoBehaviour
{
    public GameObject[] closeWindows;
    public GameObject[] openWindows;

    

    public void OpenTargetWindow()
    {
        foreach(GameObject window in closeWindows)
        {
            window.SetActive(false);
        }
        foreach (GameObject window in openWindows)
        {
            window.SetActive(true);
        }
    }
}
