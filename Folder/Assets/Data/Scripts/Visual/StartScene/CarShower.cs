using System.Collections.Generic;
using UnityEngine;

public class CarShower : MonoBehaviour
{
    [SerializeField] private Transform carSpawnPoint;
    private Dictionary<string, GameObject> carsTransforms = new Dictionary<string, GameObject>();
    private GameConfig.Car[] Cars => Game.Config.GetCars;
    public string SelectedCarId => Cars[currentCarId].Id;
    private int currentCarId = 0;
    
    void Start()
    {
        if (!Game.Instance || !Game.Instance.IsInit)
            return;

        var cars = Cars;
        if (cars.Length == 0)
        {
            Debug.LogError("No cars are configured in GameConfig.", this);
            return;
        }

        foreach (var car in cars)
        {
            var instance = Instantiate(car.CardModel, carSpawnPoint);
            carsTransforms.Add(car.Id, instance);
            instance.SetActive(false);
        }
        currentCarId = Mathf.Clamp(Game.Player.settings.LastChoosedCar, 0, cars.Length - 1);
        carsTransforms[cars[currentCarId].Id].SetActive(true);
        var instanceView = Instantiate(Game.Config.views.GetSelectCarView);
        instanceView.Init(this);
    }

    public void NextCarChoose()
    {
        carsTransforms[Cars[currentCarId].Id].SetActive(false);
        currentCarId++;
        if (currentCarId >= Cars.Length) 
           currentCarId = 0; 
        Game.Player.settings.SetLastChoosedCar(currentCarId);
        carsTransforms[Cars[currentCarId].Id].SetActive(true);

    }

    public void PreviousCarChoose()
    {
        carsTransforms[Cars[currentCarId].Id].SetActive(false);
        currentCarId--;
        if (currentCarId < 0)
            currentCarId = Cars.Length - 1;
        Game.Player.settings.SetLastChoosedCar(currentCarId);
        carsTransforms[Cars[currentCarId].Id].SetActive(true);
    }
}
