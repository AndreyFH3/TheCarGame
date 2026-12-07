public static class Race
{
    public static DefaultRaceSettings Settings { get; private set; }

    public static void SetSettings(DefaultRaceSettings settings) => Settings = settings;
}

public class DefaultRaceSettings
{
    public string carId;
    public string trackId;
    public bool isDay;
    public Reward reward;
    public RaceType raceType;
    public int laps;
}
