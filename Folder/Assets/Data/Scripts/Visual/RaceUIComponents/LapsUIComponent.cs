using TMPro;
using UnityEngine;

public class LapsUIComponent : RaceUIComponent
{
    [SerializeField] private TextMeshProUGUI lapsText;
    private RaceController controller;

    public override void Init(RaceController raceController)
    {
        controller = raceController;
        controller.OnLapChanged += ShowLap;
        ShowLap(controller.CurrentLap);
    }

    private void OnDestroy()
    {
        if (controller != null)
            controller.OnLapChanged -= ShowLap;
    }

    private void ShowLap(int lap)
    {
        lapsText.text = $"{Localization.Get("Lap")}: {lap}/{controller.Laps}";
    }
}
