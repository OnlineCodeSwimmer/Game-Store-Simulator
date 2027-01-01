using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MainMenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDeselectHandler
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.IsInteractable())
        {
            return;
        }

        button.Select();
        FadeBackground(button.colors.highlightedColor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        FadeBackground(button.colors.normalColor);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        // 键盘切换选项时，淡出鼠标仍停留的旧按钮。
        FadeBackground(button.colors.normalColor);
    }

    private void FadeBackground(Color color)
    {
        button.targetGraphic.CrossFadeColor(color, button.colors.fadeDuration, true, true);
    }
}
