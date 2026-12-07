using GamePush;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [Space(10)]
    [SerializeField] private AudioSource firstPlayer;
    [SerializeField] private AudioSource secondPlayer;
    [Space(10)]
    [SerializeField] private float timeToChangeTracks = 1.5f;
    
    private float currentTrackTime;
    private string currentSceneName = "";


    private static SoundPlayer player;
    public static SoundPlayer Player => player;

    private void Awake()
    {
        if (!player)
        {
            player = this;
            GP_Ads.OnAdsStart += OnAdShow;
            GP_Ads.OnAdsClose += OnAdClose;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Play(AudioClip music)
    {
        bool useSecond = firstPlayer.isPlaying;
        firstPlayer.Stop();
        secondPlayer.Stop();
        if (!music)
            return;

        currentTrackTime = Mathf.Max(0.1f, music.length - timeToChangeTracks);
        var source = useSecond ? secondPlayer : firstPlayer;
        source.clip = music;
        source.Play();
    }

    public void PlayMenuMusic()
    {
        var music = Game.Config.SoundConfig.MenuSound;
        Play(music);
    }

    public void PlayRaceMusic()
    {
        var music = Game.Config.SoundConfig.RaceSound;
        Play(music);
    }

    private void Update()
    {
        var isClipNeedChange = currentTrackTime -= Time.deltaTime;
        if (isClipNeedChange < 0 || currentSceneName != SceneManager.GetActiveScene().name)
        {
            currentSceneName = SceneManager.GetActiveScene().name;
            if (currentSceneName == SceneNames.TRACK_SCENE)
                PlayRaceMusic();
            else
                PlayMenuMusic();
        }
    }

    public void SetMusic(bool value)
    {
        mixer.SetFloat("Music", value ? 0 : -80);
    }

    public void SetCarSound(bool value)
    {
        mixer.SetFloat("CarSound", value ? 0 : -80);
    }

    private void OnAdShow()
    {
        AudioListener.volume = 0;
    }

    private void OnAdClose(bool value)
    {
        AudioListener.volume = 1;
    }

    private void OnDestroy()
    {
        if (player != this)
            return;

        GP_Ads.OnAdsStart -= OnAdShow;
        GP_Ads.OnAdsClose -= OnAdClose;
        player = null;
    }

}

public static class SceneNames
{
    public const string TRACK_SCENE = "Track";
    public const string START_SCENE_SCENE = "StartScene";
    public const string GARAGE_SCENE_SCENE = "GarageScene";
}
