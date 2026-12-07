using UnityEngine;

public class SelectCarView : MonoBehaviour
{
    [SerializeField] private RectTransform boughtUI;
    [SerializeField] private RectTransform toBuyUI;
    [SerializeField] private RewardView priceShower;


    private CarShower showerCars;
    private CarShop shop => Game.Player.carShop;

    public void Init(CarShower shower)
    {
        showerCars = shower;
        SetUICondition();
    }

    public void NextCarChoose()
    {
        showerCars.NextCarChoose();
        SetUICondition();
    }

    public void PreviousCarChoose()
    {
        showerCars.PreviousCarChoose();
        SetUICondition();
    }

    private void SetUICondition()
    {
        if (shop.Check(showerCars.SelectedCarId))
        {
            boughtUI.gameObject.SetActive(true);
            toBuyUI.gameObject.SetActive(false);
        }
        else
        {
            priceShower.SetValues(null, Game.Config.statsConfig.GetCarPrice(showerCars.SelectedCarId).ToString());
            boughtUI.gameObject.SetActive(false);
            toBuyUI.gameObject.SetActive(true);
        }
    }

    public void BuyCar()
    {
        if (shop.TryBuy(showerCars.SelectedCarId))
        {
            SetUICondition();
        }
    }

    public void OpenCarUpgradeView()
    {
        var instance = Instantiate(Game.Config.views.GetCarUpgradeView);
        instance.Init(showerCars.SelectedCarId);
        instance.OnClose += () => { gameObject.SetActive(true); };
        gameObject.SetActive(false);
    }

    public void SelectTrack()
    {
        if (!shop.Check(showerCars.SelectedCarId))
            return;

        var instance = Instantiate(Game.Config.views.GetChooseMapSelectView);
        instance.OnClose += () => { gameObject.SetActive(true); };
        instance.Init(showerCars.SelectedCarId);
        gameObject.SetActive(false);
    }
}
