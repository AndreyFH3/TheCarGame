using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class RaceController
{
    private int checkpointCount;
    private int lastCheckpoint;
    private bool wrongWay;
    private float startTime;
    private float finishTime;

    public abstract RaceType RaceType { get; }
    public bool Pause { get; private set; }
    public bool IsStarted { get; private set; }
    public bool IsFinished { get; private set; }
    public float RaceTime => IsFinished ? finishTime : IsStarted ? Time.time - startTime : 0f;
    public int Laps { get; private set; }
    public int CurrentLap { get; private set; } = 1;
    public int EarnedReward { get; private set; }
    public PrometeoCarController CarController { get; private set; }
    public DefaultRaceSettings RaceSettings { get; private set; }

    public event Action<int> OnLapChanged;
    public event Action<bool> OnPlayerWrongWay;

    public virtual void Init(PrometeoCarController car, List<TrackWay> checkpoints, DefaultRaceSettings settings)
    {
        CarController = car;
        RaceSettings = settings;
        Laps = Mathf.Max(1, settings.laps);
        checkpointCount = checkpoints.Count;
        lastCheckpoint = checkpointCount;
        foreach (var checkpoint in checkpoints)
            checkpoint.OnColliderTouched += OnControlPointPassed;

        var upgrades = Game.Player.GetCarCharacteristics(settings.carId);
        CarController.maxSpeed += (int)upgrades.GetBonus(CharacteristicType.speed);
        CarController.accelerationMultiplier += (int)upgrades.GetBonus(CharacteristicType.boost);
        CarController.steeringSpeed += upgrades.GetBonus(CharacteristicType.controllability) * 0.3f;
        CarController.SetDrivingEnabled(false);
    }

    public void StartRace()
    {
        if (IsStarted)
            return;

        startTime = Time.time;
        IsStarted = true;
        CarController.SetDrivingEnabled(true);
    }

    public void OnControlPointPassed(int checkpoint)
    {
        if (!IsStarted || Pause || IsFinished || checkpoint == lastCheckpoint)
            return;

        int expected = lastCheckpoint % checkpointCount + 1;
        bool outOfOrder = checkpoint != expected;
        if (wrongWay != outOfOrder)
        {
            wrongWay = outOfOrder;
            OnPlayerWrongWay?.Invoke(wrongWay);
        }

        if (outOfOrder)
            return;

        lastCheckpoint = checkpoint;
        if (checkpoint != checkpointCount)
            return;

        if (CurrentLap == Laps)
        {
            Finish();
            return;
        }

        CurrentLap++;
        OnLapChanged?.Invoke(CurrentLap);
    }

    protected bool CanScore => IsStarted && !Pause && !IsFinished && !wrongWay;

    public void SetPaused()
    {
        if (IsFinished)
            return;

        Pause = true;
        CarController.SetDrivingEnabled(false);
        Time.timeScale = 0f;
    }

    public void SetUnpaused()
    {
        Pause = false;
        CarController.SetDrivingEnabled(IsStarted && !IsFinished);
        Time.timeScale = 1f;
    }

    public void ExitRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.GARAGE_SCENE_SCENE);
    }

    private void Finish()
    {
        finishTime = RaceTime;
        IsFinished = true;
        CarController.SetDrivingEnabled(false);
        EarnedReward = CalculateReward();
        Game.Player.wallet.EarnSoft(EarnedReward);
        var view = UnityEngine.Object.Instantiate(Game.Config.views.GetFinishCanvas);
        view.Init(this);
    }

    protected abstract int CalculateReward();
}

public class CircleRaceController : RaceController
{
    public override RaceType RaceType => RaceType.defaultRace;

    protected override int CalculateReward()
    {
        var times = Game.Config.statsConfig.GetTrackTimes(RaceSettings.trackId);
        var reward = RaceSettings.reward;
        if (RaceTime <= times.ThreeStar)
            return reward.AmountThree;
        if (RaceTime <= times.TwoStar)
            return reward.AmountTwo;
        return reward.AmountOne;
    }
}

public class DriftRaceController : RaceController
{
    public override RaceType RaceType => RaceType.driftRace;
    public float DriftPoints { get; private set; }
    public event Action<float> OnDrift;

    public override void Init(PrometeoCarController car, List<TrackWay> checkpoints, DefaultRaceSettings settings)
    {
        base.Init(car, checkpoints, settings);
        car.OnDrift += CalculatePoints;
    }

    private void CalculatePoints()
    {
        if (!CanScore)
            return;

        // Preserve the scoring scale at Unity's original 50 Hz physics step.
        DriftPoints += CarController.carSpeed * (Time.fixedDeltaTime / 0.02f);
        OnDrift?.Invoke(DriftPoints);
    }

    protected override int CalculateReward()
    {
        var points = Game.Config.statsConfig.GetTrackPoints(RaceSettings.trackId);
        var reward = RaceSettings.reward;
        if (DriftPoints >= points.ThreeStar)
            return reward.AmountThree;
        if (DriftPoints >= points.TwoStar)
            return reward.AmountTwo;
        return DriftPoints >= points.OneStar ? reward.AmountOne : 0;
    }
}

public enum RaceType { defaultRace = 1, driftRace = 2 }

public static class RaceControllerCreator
{
    public static RaceController GetController(RaceType race)
    {
        switch (race)
        {
            case RaceType.defaultRace:
                return new CircleRaceController();
            case RaceType.driftRace:
                return new DriftRaceController();
            default:
                throw new ArgumentOutOfRangeException(nameof(race), race, "Unknown race mode.");
        }
    }
}
