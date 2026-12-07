using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CarShop : Shop
{
    [SerializeField] public List<string> carIds = new List<string>();
    
    private Wallet wallet => Game.Player.wallet;

    public override bool TryBuy(string carId)
    {
        var price = Game.Config.statsConfig.GetCarPrice(carId);
        if (price != int.MaxValue && !Check(carId) && wallet.TrySpend(price))
        {
            carIds.Add(carId);
            wallet.CommitChange();
            return true;
        }
        return false;
    }

    public override bool Check(string carId)
    {
        var res = carIds.Find(x => x == carId);
        return res is not null;
    }
}

[System.Serializable]
public class MapShop : Shop
{
    [SerializeField] public List<string> mapsIds = new List<string>();

    private Wallet wallet => Game.Player.wallet;

    public override bool TryBuy(string mapId)
    {
        var price = Game.Config.statsConfig.GetMapPrice(mapId);
        if (price != int.MaxValue && !Check(mapId) && wallet.TrySpend(price))
        {
            mapsIds.Add(mapId);
            wallet.CommitChange();
            return true;
        }
        return false;
    }

    public override bool Check(string carId)
    {
        var res = mapsIds.Find(x => x == carId);
        return res is not null;
    }
}

[System.Serializable]
public abstract class Shop
{
    public abstract bool TryBuy(string id);

    public abstract bool Check(string carId);

}
