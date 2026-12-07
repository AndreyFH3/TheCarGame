using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseMapSelectView : MonoBehaviour
{
    [SerializeField] private MapRaceView mapSpriteReference;
    [SerializeField] private RectTransform contentPanel;
    [SerializeField] private HorizontalLayoutGroup hlg;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float snapForce = 10f;
    [SerializeField] private RectTransform buttonsToRace;
    [SerializeField] private RewardView priceShower;

    private string[] trackIds;
    private string carId;
    private int selectedIndex = -1;
    private float cardStep;
    private float cardWidth;

    private MapShop Shop => Game.Player.mapShop;
    public Action OnClose;

    public void Init(string selectedCarId)
    {
        carId = selectedCarId;
        trackIds = Game.Config.GetTrackIds().ToArray();
        cardWidth = ((RectTransform)mapSpriteReference.transform).rect.width;
        cardStep = Mathf.Max(1f, cardWidth + hlg.spacing);
        foreach (var trackId in trackIds)
        {
            var card = Instantiate(mapSpriteReference, contentPanel);
            card.SetMapImage(Game.Config.GetTrack(trackId).MapSprite);
        }

        mapSpriteReference.gameObject.SetActive(false);
        SelectNearestCard();
        RefreshMap();
    }

    private void LateUpdate()
    {
        if (trackIds == null || trackIds.Length == 0)
            return;

        int previousIndex = selectedIndex;
        SelectNearestCard();
        if (selectedIndex != previousIndex)
            RefreshMap();

        // The Scroll EventTrigger disables this component while the user is dragging.
        if (scrollRect.velocity.sqrMagnitude > 200f * 200f)
            return;

        var viewport = scrollRect.viewport ? scrollRect.viewport : (RectTransform)scrollRect.transform;
        var position = contentPanel.anchoredPosition;
        float firstCenter = hlg.padding.left + cardWidth * 0.5f;
        float availableScroll = Mathf.Max(0f, contentPanel.rect.width - viewport.rect.width);
        float offset = Mathf.Clamp(firstCenter + selectedIndex * cardStep - viewport.rect.width * 0.5f,
            0f, availableScroll);
        float target = -viewport.rect.width * 0.5f - offset;
        if (Mathf.Abs(target - position.x) < 0.5f)
            position.x = target;
        else
            position.x = Mathf.Lerp(position.x, target, snapForce * Time.unscaledDeltaTime);
        scrollRect.velocity = Vector2.zero;
        contentPanel.anchoredPosition = position;
    }

    private void SelectNearestCard()
    {
        if (trackIds.Length == 0)
            return;

        float distanceFromFirst = -contentPanel.anchoredPosition.x - hlg.padding.left - cardWidth * 0.5f;
        selectedIndex = Mathf.Clamp(Mathf.RoundToInt(distanceFromFirst / cardStep), 0, trackIds.Length - 1);
    }

    private void RefreshMap()
    {
        bool hasSelection = selectedIndex >= 0;
        bool owned = hasSelection && Shop.Check(trackIds[selectedIndex]);
        buttonsToRace.gameObject.SetActive(owned);
        priceShower.gameObject.SetActive(hasSelection && !owned);
        if (hasSelection && !owned)
            priceShower.SetValues(null, Game.Config.statsConfig.GetMapPrice(trackIds[selectedIndex]).ToString());
    }

    public void BuyMap()
    {
        if (selectedIndex >= 0 && Shop.TryBuy(trackIds[selectedIndex]))
            RefreshMap();
    }

    public void StartCircleRace() => StartRace(RaceType.defaultRace);
    public void StartDriftRace() => StartRace(RaceType.driftRace);

    private void StartRace(RaceType mode)
    {
        if (selectedIndex < 0 || !Shop.Check(trackIds[selectedIndex]))
            return;

        var track = Game.Config.GetTrack(trackIds[selectedIndex]);
        Race.SetSettings(new DefaultRaceSettings
        {
            carId = carId,
            trackId = track.Id,
            reward = track.RaceReward,
            raceType = mode,
            laps = track.Circles
        });
        SceneManager.LoadScene(SceneNames.TRACK_SCENE);
    }

    public void Close()
    {
        OnClose?.Invoke();
        Destroy(gameObject);
    }
}
