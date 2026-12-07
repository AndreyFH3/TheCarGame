using TMPro;
using UnityEngine;

public class SpeedometrUIComponent : RaceUIComponent
{
    [SerializeField] private TextMeshProUGUI speedText;
    private RaceController controller;

    public override void Init(RaceController controller)
    {
        this.controller = controller;
        controller.CarController.OnSpeedChanged += UpdateText;
        UpdateText(0);

    }

    private void OnDestroy()
    {
        if (controller != null && controller.CarController)
            controller.CarController.OnSpeedChanged -= UpdateText;
    }

    private void UpdateText(float speed)
    {
        if(!controller.Pause)
            speedText.text = speed.ToString() + Localization.Get("CarSpeed");
    }
}
