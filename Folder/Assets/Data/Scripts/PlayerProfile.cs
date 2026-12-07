using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerProfile
{
    [SerializeField] private List<CarCharacteristics> characteristicsCar = new List<CarCharacteristics>();
    [SerializeField] public CarShop carShop = new CarShop()
    {
       carIds = new List<string>()
       {
           "DefaultCar"
       }
    };
    [SerializeField] public MapShop mapShop = new MapShop()
    {
        mapsIds = new List<string>()
       {
           "FirstRace"
       }
    };
    [SerializeField] public Settings settings = new Settings();

    public Wallet wallet = new Wallet();
    public RateGame rate = new RateGame();

    [SerializeField] private bool isInited = false;
    [SerializeField] public bool isShowedHowTo = false;
    public bool IsInited => isInited;
    public CarCharacteristics GetCarCharacteristics(string carId) => characteristicsCar.Find(x => x.Id == carId);
    public void Init()
    {
        foreach (var car in Game.Config.GetCars)
        {
            if (GetCarCharacteristics(car.Id) == null)
                characteristicsCar.Add(new CarCharacteristics(car.Id));
        }
        isInited = true;
    }
}

[System.Serializable]
public class Wallet
{
    [SerializeField] private int softCurrency = 0;
    public int SoftCurrency => softCurrency;
    public event Action OnCurrencyChanged;

    internal bool TrySpend(int value)
    {
        if (!CheckSoftEnough(value))
            return false;

        softCurrency -= value;
        return true;
    }

    public bool CheckSoftEnough(int value)
    {
        return value >= 0 && value <= softCurrency;
    }

    public void EarnSoft(int value)
    {
        if (value <= 0)
            return;

        softCurrency = (int)Math.Min(int.MaxValue, (long)softCurrency + value);
        CommitChange();
    }

    internal void CommitChange()
    {
        SaveAndLoad.SaveProfile();
        OnCurrencyChanged?.Invoke();
    }
}

public enum CharacteristicType { speed = 0, boost = 1, controllability = 2 }

[System.Serializable]
public class CarCharacteristics
{
    [SerializeField] private string carId;
    [SerializeField] private List<CarCharacteristic> characteristics = new List<CarCharacteristic>();
    public string Id => carId;
    public CarCharacteristic[] Characteristics => characteristics.ToArray();
    public float GetBonus(CharacteristicType type) => characteristics.Find(item => item.Type == type)?.CalculatedPower ?? 0f;
    
    public CarCharacteristics(string id)
    {
        this.carId = id;
        foreach(CharacteristicType characteristicType in Enum.GetValues(typeof(CharacteristicType)))
        {
            var characteristic = characteristics.Find(x => x.Type == characteristicType);
            if (characteristic is null)
            {
                characteristic = new CarCharacteristic(characteristicType, id);
                characteristics.Add(characteristic);
            }
        }
    }
}

[System.Serializable]
public class CarCharacteristic
{
    [SerializeField] private int level = 1;
    [SerializeField] private CharacteristicType type;
    [SerializeField] private float calculatedPower;
    [SerializeField] private string carId;

    public bool CanUpgrade => !IsMaxUpgrade && NextUpgrade != null && Game.Player.wallet.CheckSoftEnough(Cost);
    private UpgradeCosts NextUpgrade => FindUpgrade(level + 1);
    
    public int Cost => NextUpgrade is UpgradeCosts upgrade ? (int)upgrade.Price : int.MaxValue;

    private const int MAX_LEVEL = 10;
    public bool IsMaxUpgrade => level >= MAX_LEVEL;
    public int Level => level;
    public CharacteristicType Type => type;
    public string CarId => carId;
    public float CalculatedPower => level <= 1 ? 0f : FindUpgrade(level)?.Bonus ?? calculatedPower;

    private UpgradeCosts FindUpgrade(int targetLevel)
    {
        return Game.Config.statsConfig.upgradeCosts.Find(entry =>
            entry.CarId == carId && entry.Level == targetLevel && entry.Type == type);
    }

    public CarCharacteristic(CharacteristicType type, string carId)
    {
        this.type = type;
        this.carId = carId;
    }
    
    public void Upgrade()
    {
        var upgrade = NextUpgrade;
        var wallet = Game.Player.wallet;
        if (IsMaxUpgrade || upgrade == null || !wallet.TrySpend((int)upgrade.Price))
            return;

        level++;
        calculatedPower = upgrade.Bonus;
        wallet.CommitChange();
    }
}
