using GamePush;
using System.IO;
using UnityEngine;

public static class SaveAndLoad
{
    private const string ACCOUNT = "Account";

    public static void SaveProfile()
    {
        var profile = Game.Player;
        var stringToSave = JsonUtility.ToJson(profile);
#if !UNITY_EDITOR
        GP_Player.Set(ACCOUNT, stringToSave);
        GP_Player.Sync();

#endif
#if UNITY_EDITOR
        string saveFilePath = Path.Combine(Application.dataPath, "PlayerProfile.json");
        File.WriteAllText(saveFilePath, stringToSave);
#endif
    }

    public static PlayerProfile LoadPlayer()
    {
#if UNITY_EDITOR
        string loadFilePath = Path.Combine(Application.dataPath, "PlayerProfile.json");
        var profileString = File.Exists(loadFilePath) ? File.ReadAllText(loadFilePath) : null;
#else
        var profileString = GP_Player.GetString(ACCOUNT);
#endif
        return string.IsNullOrEmpty(profileString) ? new PlayerProfile() : JsonUtility.FromJson<PlayerProfile>(profileString);
    }
}
