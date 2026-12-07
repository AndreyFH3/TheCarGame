using UnityEngine;
using UnityEngine.UI;

public class RewardAfterRaceView : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private RewardAfterRace rewarder;
    [SerializeField, Range(0, 5)] private float speed = 0.1f;

    private int baseReward;
    private float elapsed;
    private bool claimed;

    public RewardAfterRace Rewarder => rewarder;

    public void Init(RaceController controller)
    {
        baseReward = controller.EarnedReward;
    }

    private void Update()
    {
        elapsed += Time.deltaTime * speed;
        slider.normalizedValue = Mathf.PingPong(elapsed, 1f);
    }

    public void GetReward()
    {
        if (claimed || baseReward <= 0)
            return;

        float selection = slider.value;
        AdRewarder.ShowRewarded(() =>
        {
            claimed = true;
            rewarder.GiveReward(baseReward, selection);
            if (this)
                gameObject.SetActive(false);
        });
    }
}
