using GamePush;
using TMPro;
using UnityEngine;

public class WalletView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyValue;
    [SerializeField] private RectTransform moneyValueRect;
    [SerializeField] private TextMeshProUGUI adReward;

    private Wallet wallet;

    private void Start()
    {
        Subscribe();
    }

    private void OnEnable()
    {
        if (Game.Instance && Game.Instance.IsInit)
            Subscribe();
    }

    private void Subscribe()
    {
        if (wallet != null || !Game.Instance || !Game.Instance.IsInit)
            return;

        wallet = Game.Player.wallet;
        wallet.OnCurrencyChanged += UpdateValue;
        UpdateValue();
        adReward.text = "+" + Game.Config.AdReward;
    }

    private void OnDisable()
    {
        if (wallet == null)
            return;

        wallet.OnCurrencyChanged -= UpdateValue;
        wallet = null;
    }

    private void Update()
    {
#if UNITY_EDITOR
        moneyValueRect.gameObject.SetActive(true);
#else
        moneyValueRect.gameObject.SetActive(GP_Ads.IsRewardedAvailable());
#endif
    }

    private void UpdateValue() => moneyValue.text = wallet.SoftCurrency.ToString();

    public void AddMoney()
    {
        if (wallet != null)
            AdRewarder.ShowRewarded(() => Game.Player.wallet.EarnSoft(Game.Config.AdReward));
    }
}
