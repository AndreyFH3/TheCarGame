using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUIComponent : RaceUIComponent
{
    [SerializeField] private Transform showPart;
    private RaceController controller;

    public override void Init(RaceController controller)
    {
        this.controller = controller;
    }

    private void Update()
    {
        if(controller.IsStarted)
            showPart.gameObject.SetActive(controller.Pause);
        else
            showPart.gameObject.SetActive(false);
    }

    public void RestartGame()
    {
        Race.SetSettings(controller.RaceSettings);
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneNames.TRACK_SCENE);
    }

    public void SetUnpaused()
    {
        controller.SetUnpaused();
    }

    public void StopRace()
    {
        controller.ExitRace();
    }
}
