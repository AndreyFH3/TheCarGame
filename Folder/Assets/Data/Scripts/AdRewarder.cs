using System;
using GamePush;
using UnityEngine;

public static class AdRewarder
{
    private static AdLoaderShower activeLoader;
    public static float SavedTimeValue { get; private set; }

    public static void SetLastTimeShoed(float value) => SavedTimeValue = value;

    public static void ShowRewarded(Action applyReward)
    {
        if (activeLoader)
            return;

#if !UNITY_EDITOR && UNITY_WEBGL
        if (!GP_Ads.IsRewardedAvailable())
            return;
#endif

        var loader = UnityEngine.Object.Instantiate(Game.Config.views.GetAdLoader);
        activeLoader = loader;
        bool rewarded = false;
        GP_Ads.ShowRewarded(string.Empty,
            _ =>
            {
                if (rewarded)
                    return;

                rewarded = true;
                applyReward();
#if UNITY_EDITOR || !UNITY_WEBGL
                CloseLoader();
#endif
            },
            () => loader.gameObject.SetActive(true),
            _ => CloseLoader());

        void CloseLoader()
        {
            if (activeLoader == loader)
                activeLoader = null;
            if (loader)
                UnityEngine.Object.Destroy(loader.gameObject);
        }
    }
}
