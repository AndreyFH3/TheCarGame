using GamePush;
using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrackSaveAndLoad : MonoBehaviour
{

    [SerializeField] private Transform trackParent;
    [SerializeField] private Transform collidersParent;

    [SerializeField] private string trackName;
    public bool IsInited => isCarSet && isTimeSelected && isTrackSet;
    [SerializeField] private Transform raceUICanvas;

    private RaceController raceController;
    private bool isCarSet;
    private bool isTimeSelected;
    private bool isTrackSet;

    public RaceController Controller => raceController;

    private void Awake()
    {
        var settings = Race.Settings;
        if (settings == null || !Game.Instance || !Game.Instance.IsInit)
            return;

        SetDayTime(settings.isDay);
        var info = LoadTrack(settings.trackId);
        if (info.Count < 2 || info.Where((checkpoint, index) => checkpoint.NumberWay != index + 1).Any())
        {
            Debug.LogError($"Track {settings.trackId} needs consecutive checkpoints numbered from 1.", this);
            return;
        }

        raceController = RaceControllerCreator.GetController(settings.raceType);
        Controller.Init(
            SetCar(settings.carId, info.Last().transform.position, info[0].transform.position),
            info,
            settings);

        SetUI(raceController.RaceType);
    }

    [Button]
    public void CheckTrack()
    {
        List<SavableTransform> savableTransforms = new List<SavableTransform>();
        List<CollidersCheckers> collidersTransforms = new List<CollidersCheckers>();

        foreach (Transform child in trackParent)
        {
            if(child.TryGetComponent(out TrackPart part))
            {
                savableTransforms.Add(part.GetSaveData());
            }
        }
        foreach (Transform child in collidersParent)
        {
            if (child.TryGetComponent(out TrackWay part))
            {
                collidersTransforms.Add(part.GetSaveData());
            }
        }

        string jsonInfo = JsonUtility.ToJson(new TrackFullInfo(collidersTransforms, savableTransforms));
        string saveFilePath = $"{Application.dataPath}/{trackName}.json";
        if (System.IO.File.Exists(saveFilePath))
        {
            Debug.LogWarning("File Exists!");
        }
        System.IO.File.WriteAllText(saveFilePath, jsonInfo);
        Debug.Log($"File {trackName}.json was saved!\nSaved Path: {saveFilePath}");
    }

    [Button]
    public List<TrackWay> LoadTrack(string trackId = "", System.Action<int> action = null)
    {
        if (string.IsNullOrEmpty(trackId))
            trackId = trackName;
        var info = Game.Config.GetTrack(trackId).trackParts;
        foreach (var child in info.GetTransforms)
        {
            var trans = Game.Config.GetTrackPart(child.Id);
            Instantiate(trans, trackParent).SetSavedData(child);
        }
        var colliders = new List<TrackWay>();
        foreach (var child in info.GetColliders.OrderBy(checkpoint => checkpoint.WayIndex))
        {
            var obj = Instantiate(Game.Config.ColliderExample, collidersParent);
            obj.SetSavedData(child);
            obj.OnColliderTouched += action;
            colliders.Add(obj);
        }
        isTrackSet = true;
        return colliders;
    }


    private PrometeoCarController SetCar(string carId, Vector3 spawnPosition, Vector3 lookAtPosition)
    {
        Vector3 direction = lookAtPosition - spawnPosition;
        direction.y = 0f;
        var carData = Instantiate(Game.Config.GetCar(carId).CarReference, spawnPosition, Quaternion.LookRotation(direction));
        carData.Init(Game.Config.statsConfig.GetCarSettings(carId), GP_Device.IsMobile());

        if (Camera.main)
            Camera.main.gameObject.AddComponent<CameraFollow>().Init(carData);

        isCarSet = true;
        return carData;
    }

    public void SetDayTime(bool isDay)
    {
        RenderSettings.skybox = Game.Config.GetSkyBox(isDay);
        isTimeSelected = true;
    }
    private void SetUI(RaceType type)
    {
        var components = Game.Config.GetRaceUICompnents(type);
        foreach (var component in components)
        {
            var instance = Instantiate(component, raceUICanvas);
            instance.Init(raceController);
        }
    }
}
