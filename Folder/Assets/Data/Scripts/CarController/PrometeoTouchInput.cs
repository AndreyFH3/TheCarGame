using UnityEngine;

public class PrometeoTouchInput : MonoBehaviour
{
    public bool changeScaleOnPressed;
    public bool buttonPressed { get; private set; }

    private RectTransform rectTransform;
    private Vector3 initialScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform)
            initialScale = rectTransform.localScale;
    }

    private void OnDisable() => ButtonUp();

    public void ButtonDown()
    {
        buttonPressed = true;
        if (changeScaleOnPressed && rectTransform)
            rectTransform.localScale = initialScale * 0.85f;
    }

    public void ButtonUp()
    {
        buttonPressed = false;
        if (changeScaleOnPressed && rectTransform)
            rectTransform.localScale = initialScale;
    }
}
