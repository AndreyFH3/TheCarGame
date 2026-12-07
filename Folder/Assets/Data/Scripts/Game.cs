using System.Collections;
using GamePush;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    private static GameConfig config;
    private static PlayerProfile player;

    public static Game Instance { get; private set; }
    public bool IsInit { get; private set; }
    public static GameConfig Config => config ? config : config = Resources.Load<GameConfig>("GameConfig");

    public static PlayerProfile Player
    {
        get
        {
            if (player == null)
            {
                player = SaveAndLoad.LoadPlayer() ?? new PlayerProfile();
                player.Init();
            }
            return player;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        Instance = null;
        player = null;
        config = null;
        Race.SetSettings(null);
    }

    private void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (SceneManager.GetActiveScene().name != SceneNames.START_SCENE_SCENE)
            SceneManager.LoadScene(SceneNames.START_SCENE_SCENE);
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        player?.rate.Dispose();
        Instance = null;
    }

    public IEnumerator Init()
    {
#if !UNITY_EDITOR && UNITY_WEBGL
        yield return new WaitUntil(() => GP_Init.isReady);
#endif
        yield return null;
        if (IsInit)
            yield break;

        Player.settings.Init();
        Player.rate.Init();
        if (PlayerPrefs.HasKey("Language"))
            Localization.Load();
        else
            Localization.SetLanguage(ConvertLanguage(GP_Language.Current()));

        IsInit = true;
    }

    private static SystemLanguage ConvertLanguage(Language language)
    {
        switch (language)
        {
            case Language.French: return SystemLanguage.French;
            case Language.Italian: return SystemLanguage.Italian;
            case Language.Russian: return SystemLanguage.Russian;
            case Language.German: return SystemLanguage.German;
            case Language.Turkish: return SystemLanguage.Turkish;
            default: return SystemLanguage.English;
        }
    }
}
