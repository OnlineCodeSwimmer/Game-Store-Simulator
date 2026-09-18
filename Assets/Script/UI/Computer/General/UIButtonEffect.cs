using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class UIButtonEffect : MonoBehaviour
{
    public enum ButtonType
    {
      SoftwareButton
    }

    public ButtonType buttonType;

    //Base Component
    [Header("Base Component")]
    public GameObject panel;

    public void PointerEnter()
    {
        ButtonDisplayEffect(true);
    }

    public void PointerExit()
    {
        ButtonDisplayEffect(false);
    }

    private void OnDisable()
    {
        if (panel != null)
        {
            panel.gameObject.SetActive(false);
        }
    }
    private void ButtonDisplayEffect(bool needDisplay)
    {
        switch (buttonType)
        {
            case ButtonType.SoftwareButton:
                panel.SetActive(needDisplay);
                break;
        }
    }
}

