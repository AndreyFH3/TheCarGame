using System.Collections;
using TMPro;
using UnityEngine;

public class StartRace : RaceUIComponent
{
    [SerializeField] private TextMeshProUGUI textMesh;
    [SerializeField] private int seconds;
    private RaceController raceController;
    public override void Init(RaceController controller)
    {
        raceController = controller;
        StartCoroutine(WaitStartRace());
    }

    private IEnumerator WaitStartRace()
    {
        raceController.SetPaused();
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            textMesh.text = remaining.ToString();
            yield return new WaitForSecondsRealtime(1);
        }
        raceController.SetUnpaused();
        raceController.StartRace();
        gameObject.SetActive(false);
    }
}
